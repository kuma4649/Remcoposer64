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

            var cursor = Cursor.Current;
            frmVstiEditor editor = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                bool isFirst = vstiEngine.Instances.Count == 0;
                var instance = vstiEngine.GetOrLoad(item, setting.outputDevice);
                if (isFirst && vstiEngine.OutputWarning != null)
                {
                    CenteredMessageBox.Show(this,
                        $"Failed to open the audio device. WaveOut is used instead.\r\n{vstiEngine.OutputWarning}",
                        "VSTi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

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
            finally
            {
                Cursor.Current = cursor;
            }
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
        }

        // 設定画面 → 音声出力 → プラグインの順に解放する
        private void UnloadAllVsti()
        {
            var editors = vstiEditors.Values.ToList();
            vstiEditors.Clear();
            foreach (var editor in editors) editor.Close();

            vstiEngine.UnloadAll();
        }
    }
}
