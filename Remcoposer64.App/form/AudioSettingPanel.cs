using Remcoposer64.Common;
using Remcoposer64.Core;
using static Remcoposer64.Common.Setting;

namespace Remcoposer64.App.form
{
    /// <summary>
    /// 音声出力の設定パネル (MDPlayer の frmSetting の出力タブに相当)。
    /// frmSetting の "Audio" タブに載せる。
    /// </summary>
    public partial class AudioSettingPanel : UserControl
    {
        private static readonly int[] Latencies = { 25, 50, 100, 150, 200, 300, 400, 500 };
        private static readonly int[] SampleRates = { 44100, 48000, 96000, 192000 };

        public AudioSettingPanel()
        {
            InitializeComponent();
        }

        public void LoadFrom(OutputDevice setting)
        {
            FillDevices(cmbWaveOut, AudioOutput.WaveOutDeviceNames, setting.WaveOutDeviceName);
            FillDevices(cmbDirectSound, AudioOutput.DirectSoundDeviceNames, setting.DirectSoundDeviceName);
            FillDevices(cmbWasapi, AudioOutput.WasapiDeviceNames, setting.WasapiDeviceName);
            FillDevices(cmbAsio, AudioOutput.AsioDeviceNames, setting.AsioDeviceName);
            rbAsio.Enabled = cmbAsio.Items.Count > 0;

            FillNumbers(cmbLatency, Latencies, setting.Latency);
            FillNumbers(cmbSampleRate, SampleRates, setting.SampleRate);
            rbShare.Checked = setting.WasapiShareMode;
            rbExclusive.Checked = !setting.WasapiShareMode;

            switch (setting.DeviceType)
            {
                case OutputDevice.DEV_WaveOut: rbWaveOut.Checked = true; break;
                case OutputDevice.DEV_DirectSound: rbDirectSound.Checked = true; break;
                case OutputDevice.DEV_Asio when rbAsio.Enabled: rbAsio.Checked = true; break;
                default: rbWasapi.Checked = true; break;
            }
            UpdateEnabled();
        }

        public void SaveTo(OutputDevice setting)
        {
            setting.DeviceType =
                rbWaveOut.Checked ? OutputDevice.DEV_WaveOut :
                rbDirectSound.Checked ? OutputDevice.DEV_DirectSound :
                rbAsio.Checked ? OutputDevice.DEV_Asio : OutputDevice.DEV_Wasapi;
            setting.WaveOutDeviceName = cmbWaveOut.SelectedItem?.ToString() ?? "";
            setting.DirectSoundDeviceName = cmbDirectSound.SelectedItem?.ToString() ?? "";
            setting.WasapiDeviceName = cmbWasapi.SelectedItem?.ToString() ?? "";
            setting.AsioDeviceName = cmbAsio.SelectedItem?.ToString() ?? "";
            setting.WasapiShareMode = rbShare.Checked;
            setting.Latency = (int)cmbLatency.SelectedItem;
            setting.SampleRate = (int)cmbSampleRate.SelectedItem;
        }

        // 一覧の取得に失敗する環境でも、画面は開けるようにする
        private static void FillDevices(ComboBox combo, Func<IEnumerable<string>> getNames, string selected)
        {
            combo.Items.Clear();
            try
            {
                foreach (string name in getNames()) combo.Items.Add(name);
            }
            catch (Exception ex)
            {
                Remcoposer64.Common.Log.ForcedWrite(ex);
            }
            if (combo.Items.Count == 0) return;
            combo.SelectedIndex = Math.Max(combo.Items.IndexOf(selected), 0);
        }

        private static void FillNumbers(ComboBox combo, int[] values, int selected)
        {
            combo.Items.Clear();
            foreach (int value in values) combo.Items.Add(value);
            if (!values.Contains(selected)) combo.Items.Add(selected);
            combo.SelectedItem = selected;
        }

        // 選んでいる方式の項目だけを有効にする
        private void UpdateEnabled()
        {
            cmbWaveOut.Enabled = rbWaveOut.Checked;
            cmbDirectSound.Enabled = rbDirectSound.Checked;
            cmbWasapi.Enabled = rbShare.Enabled = rbExclusive.Enabled = rbWasapi.Checked;
            cmbAsio.Enabled = btnAsioPanel.Enabled = rbAsio.Checked;
            cmbLatency.Enabled = !rbAsio.Checked; // ASIO の遅延はドライバー側で設定する
        }

        private void OutputType_CheckedChanged(object sender, EventArgs e)
        {
            UpdateEnabled();
        }

        private void btnAsioPanel_Click(object sender, EventArgs e)
        {
            if (cmbAsio.SelectedItem == null) return;
            try
            {
                using var asio = new NAudio.Wave.AsioOut(cmbAsio.SelectedItem.ToString());
                asio.ShowControlPanel();
            }
            catch (Exception ex)
            {
                Remcoposer64.Common.Log.ForcedWrite(ex);
                CenteredMessageBox.Show(this, $"Failed to open the ASIO control panel.\r\n{ex.Message}",
                    "Audio Settings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
