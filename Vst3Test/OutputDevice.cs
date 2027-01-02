using System.Xml.Serialization;

namespace Vst3Test
{
    /// <summary>
    /// 音声出力の設定 (MDPlayer の Setting.OutputDevice を移植)
    /// </summary>
    [Serializable]
    public class OutputDevice
    {
        public const int DEV_WaveOut = 0;
        public const int DEV_DirectSound = 1;
        public const int DEV_Wasapi = 2;
        public const int DEV_Asio = 3;

        public int DeviceType { get; set; } = DEV_Wasapi;
        public int Latency { get; set; } = 50;
        public string WaveOutDeviceName { get; set; } = "";
        public string DirectSoundDeviceName { get; set; } = "";
        public string WasapiDeviceName { get; set; } = "";
        public bool WasapiShareMode { get; set; } = true;
        public string AsioDeviceName { get; set; } = "";
        public int SampleRate { get; set; } = 48000;

        public OutputDevice Copy() => (OutputDevice)MemberwiseClone();

        // 試作用の保存先。本体へ移すときは Setting の Save / Load に含める
        private static string FilePath => Path.Combine(AppContext.BaseDirectory, "OutputDevice.xml");

        public static OutputDevice Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new OutputDevice();
                using var reader = new StreamReader(FilePath);
                return (OutputDevice)new XmlSerializer(typeof(OutputDevice)).Deserialize(reader);
            }
            catch (Exception)
            {
                // 壊れた設定ファイルは既定値にする
                return new OutputDevice();
            }
        }

        public void Save()
        {
            using var writer = new StreamWriter(FilePath);
            new XmlSerializer(typeof(OutputDevice)).Serialize(writer, this);
        }
    }
}
