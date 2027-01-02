using Remcoposer64.App.form;
using Remcoposer64.Common;
using Remcoposer64.Core;
using Remcoposer64.ProjectData;

namespace Remcoposer64.App
{
    // VSTi の読み込みと設定画面
    public partial class frmMain
    {
        private readonly VstiEngine vstiEngine = new();
        private readonly Dictionary<string, frmVstiEditor> vstiEditors = new();

        private void OpenVstiEditor(VstiPaletteItem item)
        {
            // すでに開いている場合は前面に出す
            if (vstiEditors.TryGetValue(item.Id, out var opened))
            {
                opened.Activate();
                return;
            }

            var instance = LoadVsti(item);
            if (instance == null) return;

            frmVstiEditor editor = null;
            try
            {
                editor = new frmVstiEditor(instance);
                editor.FormClosed += (s, e) =>
                {
                    // 解放のために閉じたとき (先に一覧から外してある) は取り込まない
                    if (vstiEditors.Remove(item.Id)) CaptureVstiStates();
                };
                vstiEditors.Add(item.Id, editor);
                editor.Show(this);
                editor.AttachView();
            }
            catch (Exception ex)
            {
                editor?.Close();
                Log.ForcedWrite(ex);
                CenteredMessageBox.Show(this, $"Failed to open {item.PluginName}.\r\n{ex.Message}",
                    "VSTi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 演奏の前に、トラックで使っている VSTi を読み込む
        private void PrepareVsti()
        {
            if (currentProject == null) return;

            var items = currentProject.Track
                .Select(t => currentProject.FindVsti(t.VstiId))
                .Where(v => v != null)
                .Distinct()
                .ToList();
            foreach (var item in items) LoadVsti(item);
        }

        // VSTi を読み込む (読み込み済みならそのまま返す)。失敗したら null
        private VstiInstance LoadVsti(VstiPaletteItem item)
        {
            var instance = vstiEngine.Find(item.Id);
            if (instance != null) return instance;

            var cursor = Cursor.Current;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                bool isFirst = vstiEngine.Instances.Count == 0;
                instance = vstiEngine.GetOrLoad(item, setting.outputDevice);
                if (isFirst && vstiEngine.OutputWarning != null)
                {
                    CenteredMessageBox.Show(this,
                        $"Failed to open the audio device. WaveOut is used instead.\r\n{vstiEngine.OutputWarning}",
                        "VSTi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                RefreshLatency();
                return instance;
            }
            catch (Exception ex)
            {
                Log.ForcedWrite(ex);
                CenteredMessageBox.Show(this, $"Failed to load {item.PluginName}.\r\n{ex.Message}",
                    "VSTi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            finally
            {
                Cursor.Current = cursor;
            }
        }

        // 読み込んでいる VSTi が変わったので、送信の遅延と表示を合わせ直す
        private void RefreshLatency()
        {
            player?.UpdateLatency();
            vstiPalette?.UpdateLatencyCells();
        }

        // StepEditor の試聴
        private async void PreviewVsti(string id, int channel, int key)
        {
            var item = currentProject?.FindVsti(id);
            if (item == null || LoadVsti(item) == null) return;

            var preview = setting.stepEditor;
            vstiEngine.Send(id, (0x90 | channel) | (key << 8) | (preview.NotePreviewVel << 16));

            // ハードウェアの試聴と同じ長さ (1秒が 48 tick)
            await Task.Delay(preview.NotePreviewGT * 1000 / 48);
            vstiEngine.Send(id, (0x80 | channel) | (key << 8));
        }

        // 設定画面で変えた音色などを曲データに取り込む
        private void CaptureVstiStates()
        {
            if (currentProject == null || !vstiEngine.CaptureStates()) return;

            currentProject.VstiPaletteModified = true;
            UpdateTitle();
        }

        private void UnloadVsti(VstiPaletteItem item)
        {
            if (vstiEditors.TryGetValue(item.Id, out var editor))
            {
                vstiEditors.Remove(item.Id);
                editor.Close();
            }
            vstiEngine.Unload(item.Id);
            RefreshLatency();
        }

        // 設定画面 → 音声出力 → プラグインの順に解放する
        private void UnloadAllVsti()
        {
            var editors = vstiEditors.Values.ToList();
            vstiEditors.Clear();
            foreach (var editor in editors) editor.Close();

            vstiEngine.UnloadAll();
            RefreshLatency();
        }
    }
}
