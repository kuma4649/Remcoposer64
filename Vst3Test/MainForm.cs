using NAudio.Vst3;
using NAudio.Wave;
using Remcoposer64.Common;

namespace Vst3Test
{
    /// <summary>
    /// VSTi を1つ読み込んで、ドの音を鳴らすだけの試作画面
    /// </summary>
    internal sealed class MainForm : Form
    {
        private const int MaxBlockSize = 2048;
        private const int MiddleC = 60;

        private readonly ComboBox cmbPlugin = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 360 };
        private readonly Button btnLoad = new() { Text = "Load", AutoSize = true };
        private readonly Button btnNote = new() { Text = "Play C (hold)", AutoSize = true, Enabled = false };
        private readonly Button btnEditor = new() { Text = "Open Editor", AutoSize = true, Enabled = false };
        private readonly Label lblStatus = new() { AutoSize = true };

        // チャンネル対応の確認用
        private readonly NumericUpDown numChannel = new() { Minimum = 1, Maximum = 16, Value = 1, Width = 60 };
        private readonly TrackBar trkVolume = new() { Minimum = 0, Maximum = 127, Value = 100, Width = 300, TickFrequency = 16 };
        private readonly TrackBar trkPan = new() { Minimum = 0, Maximum = 127, Value = 64, Width = 300, TickFrequency = 16 };
        private readonly NumericUpDown numProgram = new() { Minimum = 1, Maximum = 128, Value = 1, Width = 60 };
        private readonly Button btnProgram = new() { Text = "Send Program", AutoSize = true };
        private readonly Label lblSupport = new() { AutoSize = true };
        private readonly Button btnParams = new() { Text = "Copy Program Info", AutoSize = true };
        private int noteChannel;

        // 音声出力の設定
        private readonly Button btnAudio = new() { Text = "Audio Settings", AutoSize = true };
        private OutputDevice outputDevice = OutputDevice.Load();

        // 0 始まりのチャンネル番号
        private int Channel => (int)numChannel.Value - 1;

        private Vst3Module module;
        private Vst3Plugin plugin;
        private IWavePlayer player;
        private EditorForm editor;

        public MainForm()
        {
            Text = "VST3 Test";
            ClientSize = new Size(480, 340);

            var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8) };
            panel.Controls.AddRange(new Control[] { cmbPlugin, btnLoad, btnNote, btnEditor, lblStatus });
            panel.SetFlowBreak(btnLoad, true);
            panel.SetFlowBreak(btnEditor, true);
            Controls.Add(panel);

            panel.SetFlowBreak(lblStatus, true);
            AddRow(panel, "Channel", numChannel);
            AddRow(panel, "Volume (CC7)", trkVolume);
            AddRow(panel, "Pan (CC10)", trkPan);
            AddRow(panel, "Program", numProgram, btnProgram);
            panel.Controls.Add(lblSupport);
            panel.SetFlowBreak(lblSupport, true);
            panel.Controls.Add(btnParams);
            btnParams.Click += (s, e) => CopyProgramInfo();
            panel.Controls.Add(btnAudio);
            btnAudio.Click += (s, e) => ShowAudioSettings();

            numChannel.ValueChanged += (s, e) => ShowSupport();
            trkVolume.ValueChanged += (s, e) =>
                plugin?.SendControlChange(7, trkVolume.Value / 127.0, channel: Channel);
            trkPan.ValueChanged += (s, e) =>
                plugin?.SendControlChange(10, trkPan.Value / 127.0, channel: Channel);
            btnProgram.Click += (s, e) =>
                plugin?.SendProgramChange((int)numProgram.Value - 1, channel: Channel);

            btnLoad.Click += (s, e) => LoadPlugin();
            btnEditor.Click += (s, e) => OpenEditor();
            btnNote.MouseDown += (s, e) =>
            {
                noteChannel = Channel;
                plugin?.SendNoteOn(MiddleC, 0.8f, noteChannel);
            };
            btnNote.MouseUp += (s, e) => plugin?.SendNoteOff(MiddleC, 0f, noteChannel);
            FormClosed += (s, e) => UnloadPlugin();

            // 標準の VST3 フォルダにあるプラグインを一覧にする
            cmbPlugin.DisplayMember = nameof(Vst3ModuleInfo.Name);
            foreach (var info in Vst3PluginScanner.EnumerateInstalled())
                cmbPlugin.Items.Add(info);

            if (cmbPlugin.Items.Count > 0) cmbPlugin.SelectedIndex = 0;
            lblStatus.Text = $"{cmbPlugin.Items.Count} plug-in(s) found";
        }

        private void LoadPlugin()
        {
            if (cmbPlugin.SelectedItem is not Vst3ModuleInfo info) return;

            UnloadPlugin();
            try
            {
                module = Vst3Module.Load(info.Path);

                Vst3ClassInfo instrument = module.GetClasses().FirstOrDefault(c => c.IsInstrument);
                if (instrument == null)
                {
                    UnloadPlugin();
                    CenteredMessageBox.Show(this, "This plug-in is not an instrument.", Text);
                    return;
                }

                // 設定のサンプリング周波数でプラグインを作る
                plugin = module.CreatePlugin(instrument, outputDevice.SampleRate, MaxBlockSize);
                StartOutput();

                btnNote.Enabled = true;
                btnEditor.Enabled = true;
                lblStatus.Text = $"{instrument.Name} : {plugin.SampleRate} Hz, {plugin.OutputChannelCount} ch";
                ShowSupport();
            }
            catch (Exception ex)
            {
                UnloadPlugin();
                CenteredMessageBox.Show(this, $"Failed to load the plug-in.\n{ex.Message}", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 設定した出力先で再生を始める。失敗したら既定の WaveOut にする (MDPlayer と同じ)
        private void StartOutput()
        {
            var source = new Vst3InstrumentSampleProvider(plugin);
            try
            {
                player = AudioOutput.Create(outputDevice, source);
                player.Play();
            }
            catch (Exception ex)
            {
                player?.Dispose();
                player = null;
                CenteredMessageBox.Show(this,
                    $"Failed to open the audio device. WaveOut is used instead.\n{ex.Message}", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                var fallback = outputDevice.Copy();
                fallback.DeviceType = OutputDevice.DEV_WaveOut;
                fallback.WaveOutDeviceName = "";
                player = AudioOutput.Create(fallback, source);
                player.Play();
            }
        }

        private void StopOutput()
        {
            player?.Stop();
            player?.Dispose();
            player = null;
        }

        private void ShowAudioSettings()
        {
            OutputDevice edited = outputDevice.Copy();
            using (var dialog = new AudioSettingForm(edited))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
            }
            outputDevice = edited;

            try
            {
                outputDevice.Save();
                if (plugin == null) return;

                if (plugin.SampleRate == outputDevice.SampleRate)
                {
                    StopOutput();
                    StartOutput();
                }
                else
                {
                    // 周波数が変わるときはプラグインを作り直す。音色などの状態は引き継ぐ
                    byte[] state = plugin.SaveState();
                    LoadPlugin();
                    plugin?.LoadState(state);
                }
            }
            catch (Exception ex)
            {
                CenteredMessageBox.Show(this, $"Failed to apply the audio settings.\n{ex.Message}", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void AddRow(FlowLayoutPanel panel, string caption, params Control[] controls)
        {
            panel.Controls.Add(new Label { Text = caption, Width = 100, Margin = new Padding(3, 8, 3, 3) });
            panel.Controls.AddRange(controls);
            panel.SetFlowBreak(controls[^1], true);
        }

        // 選んだチャンネルに、プラグインが割り当てを持っているかを表示する
        private void ShowSupport()
        {
            if (plugin == null)
            {
                lblSupport.Text = "";
                return;
            }

            static string YesNo(bool value) => value ? "yes" : "no";
            lblSupport.Text =
                $"ch{Channel + 1} : CC7={YesNo(plugin.HasControllerMapping(Channel, 7))}, " +
                $"CC10={YesNo(plugin.HasControllerMapping(Channel, 10))}, " +
                $"PitchBend={YesNo(plugin.HasControllerMapping(Channel, 129))}, " +
                $"Program={(plugin.HasProgramChangeOn(Channel) ? "yes" : "event")}";
        }

        // Program Change に関係しそうな情報をクリップボードへ書き出す (調査用)
        private void CopyProgramInfo()
        {
            if (plugin == null) return;

            var text = new System.Text.StringBuilder();
            text.AppendLine($"{plugin.ClassInfo.Name} {plugin.ClassInfo.Version}");
            text.AppendLine($"Parameters: {plugin.Parameters.Count}");

            text.AppendLine($"Units: {plugin.Units.Count}");
            foreach (var unit in plugin.Units.Take(40))
                text.AppendLine($"  id={unit.Id} parent={unit.ParentId} list={unit.ProgramListId} {unit.Name}");

            text.AppendLine($"Program lists: {plugin.ProgramLists.Count}");
            foreach (var list in plugin.ProgramLists.Take(40))
                text.AppendLine($"  id={list.Id} count={list.Programs.Count} {list.Name}");

            var related = plugin.Parameters
                .Where(p => p.IsProgramChange
                    || p.Title.Contains("prog", StringComparison.OrdinalIgnoreCase)
                    || p.Title.Contains("preset", StringComparison.OrdinalIgnoreCase)
                    || p.Title.Contains("bank", StringComparison.OrdinalIgnoreCase))
                .ToList();
            text.AppendLine($"Related parameters: {related.Count}");
            foreach (var p in related.Take(60))
                text.AppendLine($"  id={p.Id} unit={p.UnitId} steps={p.StepCount} flags={p.Flags} {p.Title}");

            Clipboard.SetText(text.ToString());
            CenteredMessageBox.Show(this, "Copied to the clipboard.", Text);
        }

        private void OpenEditor()
        {
            if (plugin == null) return;

            // すでに開いている場合は前面に出す
            if (editor != null)
            {
                editor.Activate();
                return;
            }

            try
            {
                Vst3PluginView view = plugin.CreateView();
                if (view == null)
                {
                    CenteredMessageBox.Show(this, "This plug-in has no editor.", Text);
                    return;
                }

                editor = new EditorForm(view, plugin.ClassInfo.Name);
                editor.FormClosed += (s, e) => editor = null;
                editor.Show(this);
                editor.AttachView();
            }
            catch (Exception ex)
            {
                editor?.Close();
                CenteredMessageBox.Show(this, $"Failed to open the editor.\n{ex.Message}", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 設定画面 → 音声出力 → プラグイン → モジュールの順に解放する
        private void UnloadPlugin()
        {
            btnNote.Enabled = false;
            btnEditor.Enabled = false;

            editor?.Close();
            editor = null;

            StopOutput();

            plugin?.Dispose();
            plugin = null;

            module?.Dispose();
            module = null;
        }
    }
}
