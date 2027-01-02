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
        private readonly Label lblStatus = new() { AutoSize = true };

        private Vst3Module module;
        private Vst3Plugin plugin;
        private WasapiPlayer player;

        public MainForm()
        {
            Text = "VST3 Test";
            ClientSize = new Size(480, 140);

            var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(8) };
            panel.Controls.AddRange(new Control[] { cmbPlugin, btnLoad, btnNote, lblStatus });
            panel.SetFlowBreak(btnLoad, true);
            panel.SetFlowBreak(btnNote, true);
            Controls.Add(panel);

            btnLoad.Click += (s, e) => LoadPlugin();
            btnNote.MouseDown += (s, e) => plugin?.SendNoteOn(MiddleC, 0.8f);
            btnNote.MouseUp += (s, e) => plugin?.SendNoteOff(MiddleC);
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

                // 出力デバイスと同じサンプリング周波数でプラグインを作る
                player = new WasapiPlayerBuilder()
                    .WithSharedMode()
                    .WithEventSync()
                    .WithLatency(50)
                    .Build();
                int sampleRate = player.DeviceMixFormat.SampleRate;

                plugin = module.CreatePlugin(instrument, sampleRate, MaxBlockSize);
                player.Init(new Vst3InstrumentSampleProvider(plugin).ToWaveProvider());
                player.Play();

                btnNote.Enabled = true;
                lblStatus.Text = $"{instrument.Name} : {sampleRate} Hz, {plugin.OutputChannelCount} ch";
            }
            catch (Exception ex)
            {
                UnloadPlugin();
                CenteredMessageBox.Show(this, $"Failed to load the plug-in.\n{ex.Message}", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 音声出力 → プラグイン → モジュールの順に解放する
        private void UnloadPlugin()
        {
            btnNote.Enabled = false;

            player?.Stop();
            player?.Dispose();
            player = null;

            plugin?.Dispose();
            plugin = null;

            module?.Dispose();
            module = null;
        }
    }
}
