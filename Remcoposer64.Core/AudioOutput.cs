using NAudio.CoreAudioApi;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using static Remcoposer64.Common.Setting;

namespace Remcoposer64.Core
{
    /// <summary>
    /// 設定に合わせた出力デバイスを作る (MDPlayer の NAudioWrap.Start を NAudio 3 向けに移植)
    /// </summary>
    public static class AudioOutput
    {
        public static List<string> WaveOutDeviceNames()
        {
            var names = new List<string>();
            for (int i = 0; i < WaveOut.DeviceCount; i++)
                names.Add(WaveOut.GetCapabilities(i).ProductName);
            return names;
        }

        public static List<string> DirectSoundDeviceNames()
            => DirectSoundOut.Devices.Select(d => d.Description).ToList();

        public static List<string> WasapiDeviceNames()
        {
            using var enumerator = new MMDeviceEnumerator();
            return enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
                .Select(WasapiName)
                .ToList();
        }

        public static string[] AsioDeviceNames() => AsioOut.GetDriverNames();

        private static string WasapiName(MMDevice device)
            => $"{device.FriendlyName} ({device.DeviceFriendlyName})";

        /// <summary>
        /// 出力デバイスを作って初期化する (Play はまだ呼ばない)。
        /// 指定した名前のデバイスが無いときは、既定のデバイスを使う。
        /// </summary>
        public static IWavePlayer Create(OutputDevice setting, ISampleProvider source)
        {
            IWavePlayer player = null;
            try
            {
                switch (setting.DeviceType)
                {
                    case OutputDevice.DEV_WaveOut:
                        // BufferMilliseconds はバッファ1個分なので、2個の合計が Latency になるようにする
                        player = new WaveOut
                        {
                            DeviceNumber = WaveOutDeviceNames().IndexOf(setting.WaveOutDeviceName),
                            NumberOfBuffers = 2,
                            BufferMilliseconds = Math.Max(setting.Latency / 2, 10),
                        };
                        player.Init(new SampleToWaveProvider16(source));
                        break;

                    case OutputDevice.DEV_DirectSound:
                        var info = DirectSoundOut.Devices
                            .FirstOrDefault(d => d.Description == setting.DirectSoundDeviceName);
                        player = info == null
                            ? new DirectSoundOut(setting.Latency)
                            : new DirectSoundOut(info.Guid, setting.Latency);
                        player.Init(new SampleToWaveProvider16(source));
                        break;

                    case OutputDevice.DEV_Asio:
                        string[] drivers = AsioDeviceNames();
                        if (drivers.Length == 0)
                            throw new InvalidOperationException("No ASIO driver is installed.");
                        string driver = drivers.Contains(setting.AsioDeviceName) ? setting.AsioDeviceName : drivers[0];
                        var asio = new AsioOut(driver);
                        player = asio;
                        if (!asio.IsSampleRateSupported(source.WaveFormat.SampleRate))
                            throw new InvalidOperationException(
                                $"The ASIO driver does not support {source.WaveFormat.SampleRate} Hz.");
                        player.Init(source.ToWaveProvider());
                        break;

                    default:
                        var builder = new WasapiPlayerBuilder()
                            .WithEventSync()
                            .WithLatency(setting.Latency);
                        builder = setting.WasapiShareMode ? builder.WithSharedMode() : builder.WithExclusiveMode();

                        using (var enumerator = new MMDeviceEnumerator())
                        {
                            MMDevice device = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
                                .FirstOrDefault(d => WasapiName(d) == setting.WasapiDeviceName);
                            if (device != null) builder = builder.WithDevice(device);
                        }

                        player = builder.Build();
                        player.Init(source.ToWaveProvider());
                        break;
                }
                return player;
            }
            catch
            {
                player?.Dispose();
                throw;
            }
        }
    }
}
