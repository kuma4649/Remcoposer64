using NAudio.Vst3;
using NAudio.Wave;
using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using System.Diagnostics;

namespace Remcoposer64.Core
{
    /// <summary>
    /// 読み込んだ VSTi 1台
    /// </summary>
    public class VstiInstance
    {
        private float[] buffer = Array.Empty<float>();
        private bool failed = false;

        public VstiPaletteItem Item { get; }
        public Vst3Plugin Plugin { get; }
        private readonly Vst3InstrumentSampleProvider source;

        // 状態が変わったかを調べるための、直前の状態
        private byte[] lastState;

        internal VstiInstance(VstiPaletteItem item, Vst3Plugin plugin)
        {
            Item = item;
            Plugin = plugin;
            source = new Vst3InstrumentSampleProvider(plugin);
            lastState = SaveState();
        }

        private byte[] SaveState()
        {
            try { return Plugin.SaveState(); }
            catch (Exception ex) { Log.ForcedWrite(ex); return null; }
        }

        /// <summary>プラグインの状態が変わっていたら Item に取り込む。変わっていれば true</summary>
        internal bool CaptureState()
        {
            byte[] state = SaveState();
            if (state == null) return false;
            if (lastState != null && state.AsSpan().SequenceEqual(lastState)) return false;

            lastState = state;
            Item.State = state;
            return true;
        }

        // 音声スレッドから呼ぶ。ステレオの mix に、この VSTi の音を足す
        internal void AddTo(Span<float> mix)
        {
            if (failed) return;
            try
            {
                int channels = source.WaveFormat.Channels;
                int frames = mix.Length / 2;
                if (buffer.Length < frames * channels) buffer = new float[frames * channels];
                Span<float> work = buffer.AsSpan(0, frames * channels);
                source.Read(work);

                // BYPASS 中も処理は進める (送った MIDI をためないように)
                if (Item.Bypass) return;

                float volume = Item.Volume / 100f;
                int right = channels > 1 ? 1 : 0;
                for (int i = 0; i < frames; i++)
                {
                    mix[i * 2] += work[i * channels] * volume;
                    mix[i * 2 + 1] += work[i * channels + right] * volume;
                }
            }
            catch (Exception ex)
            {
                failed = true;
                Log.ForcedWrite(ex);
            }
        }
    }

    /// <summary>
    /// VSTi を読み込み、音を混ぜて、設定の出力デバイスで鳴らす
    /// </summary>
    public class VstiEngine : ISampleProvider
    {
        private const int MaxBlockSize = 2048;

        // 音声スレッドと、追加・削除を排他する
        private readonly object sync = new();
        private readonly List<VstiInstance> instances = new();

        // 同じ DLL を使う VSTi があるので、モジュールは全部解放するときまで残す
        private readonly Dictionary<string, Vst3Module> modules = new(StringComparer.OrdinalIgnoreCase);

        private IWavePlayer player;

        // MIDI の送信と解放を排他する (音声の処理を待たないように sync とは分ける)
        private readonly object sendSync = new();

        public WaveFormat WaveFormat { get; private set; }

        // 他の音源と発音を揃えるための、送信の遅延 (ms)
        private Dictionary<string, int> delays = new();
        private readonly Dictionary<string, long> lastDue = new();
        private readonly PriorityQueue<(string Id, int Message, byte[] SysEx), (long Due, long Order)> pending = new();
        private readonly Stopwatch clock = Stopwatch.StartNew();
        private long order = 0;
        private Thread scheduler;

        // 出力デバイスの遅延 (ms)
        private double outputLatencyMs = 0;

        public IReadOnlyList<VstiInstance> Instances => instances;

        /// <summary>出力デバイスが開けず、WaveOut に切り替えたときの理由。無ければ null</summary>
        public string OutputWarning { get; private set; }

        public VstiInstance Find(string id) => instances.FirstOrDefault(i => i.Item.Id == id);

        /// <summary>
        /// パレットの行の VSTi を返す。まだ読み込んでいなければ読み込んで、音声出力も始める。
        /// 失敗したときは例外を投げる。
        /// </summary>
        public VstiInstance GetOrLoad(VstiPaletteItem item, Setting.OutputDevice output)
        {
            var instance = Find(item.Id);
            if (instance != null) return instance;

            // プラグインを読み込むとカレントディレクトリが変わることがあるので、後で戻す
            string currentDirectory = Environment.CurrentDirectory;
            Vst3Plugin plugin = null;
            try
            {
                if (WaveFormat == null)
                    WaveFormat = WaveFormat.CreateIeeeFloatWaveFormat(output.SampleRate, 2);

                // 保存した場所に無ければ、インストール済みの一覧から同じ名前を探す
                string path = item.PluginPath;
                if (!File.Exists(path) && !Directory.Exists(path))
                    path = VstiCatalog.Installed.FirstOrDefault(v => v.Name == item.PluginName)?.Path;
                if (path == null)
                    throw new FileNotFoundException($"{item.PluginName} is not installed.");

                if (!modules.TryGetValue(path, out var module))
                {
                    module = Vst3Module.Load(path);
                    modules.Add(path, module);
                }

                var classes = module.GetClasses().Where(c => c.IsInstrument).ToList();
                var cls = classes.FirstOrDefault(c => c.Name == item.PluginName) ?? classes.FirstOrDefault()
                    ?? throw new InvalidOperationException($"{item.PluginName} is not an instrument.");

                plugin = module.CreatePlugin(cls, WaveFormat.SampleRate, MaxBlockSize);
                if (item.State != null)
                {
                    try { plugin.LoadState(item.State); }
                    catch (Exception ex) { Log.ForcedWrite(ex); }
                }

                instance = new VstiInstance(item, plugin);
                lock (sendSync) lock (sync) instances.Add(instance);
            }
            catch
            {
                plugin?.Dispose();
                throw;
            }
            finally
            {
                Environment.CurrentDirectory = currentDirectory;
            }

            if (player == null)
            {
                StartOutput(output);
                // デバイスから取得できなければ、設定の値を使う
                outputLatencyMs = player is IWaveLatency latency
                    ? latency.AverageLatency.TotalMilliseconds
                    : output.Latency;
            }
            return instance;
        }

        // 設定した出力先で再生を始める。失敗したら既定の WaveOut にする
        private void StartOutput(Setting.OutputDevice output)
        {
            OutputWarning = null;
            try
            {
                player = AudioOutput.Create(output, this);
                player.Play();
            }
            catch (Exception ex)
            {
                Log.ForcedWrite(ex);
                player?.Dispose();
                player = null;
                OutputWarning = ex.Message;

                var fallback = output.Copy();
                fallback.DeviceType = Setting.OutputDevice.DEV_WaveOut;
                fallback.WaveOutDeviceName = "";
                player = AudioOutput.Create(fallback, this);
                player.Play();
            }
        }

        /// <summary>状態が変わった VSTi があれば Item に取り込む。あれば true</summary>
        public bool CaptureStates()
        {
            bool changed = false;
            foreach (var instance in instances)
                changed |= instance.CaptureState();
            return changed;
        }

        public void Unload(string id)
        {
            var instance = Find(id);
            if (instance == null) return;

            lock (sendSync) lock (sync) instances.Remove(instance);
            DisposePlugin(instance);
        }

        public void UnloadAll()
        {
            try
            {
                player?.Stop();
                player?.Dispose();
            }
            catch (Exception ex) { Log.ForcedWrite(ex); }
            player = null;
            WaveFormat = null;

            var removed = instances.ToList();
            lock (sendSync) lock (sync) instances.Clear();
            foreach (var instance in removed) DisposePlugin(instance);

            foreach (var module in modules.Values)
            {
                try { module.Dispose(); }
                catch (Exception ex) { Log.ForcedWrite(ex); }
            }
            modules.Clear();
        }

        private static void DisposePlugin(VstiInstance instance)
        {
            try { instance.Plugin.Dispose(); }
            catch (Exception ex) { Log.ForcedWrite(ex); }
        }

        /// <summary>自動で分かる遅延 (出力デバイス + プラグイン)。読み込んでいなければ null</summary>
        public double? GetAutoLatency(string id)
        {
            var instance = Find(id);
            if (instance == null) return null;
            return outputLatencyMs + instance.Plugin.LatencySamples * 1000.0 / WaveFormat.SampleRate;
        }

        /// <summary>読み込んでいる VSTi の遅延 (手入力の補正を含む)</summary>
        public Dictionary<string, double> GetLatencies()
            => instances.ToDictionary(i => i.Item.Id,
                i => (GetAutoLatency(i.Item.Id) ?? 0) + i.Item.LatencyAdjust);

        public void SetDelays(Dictionary<string, int> value)
        {
            lock (sendSync) delays = value;
        }

        /// <summary>MIDI のショートメッセージを VSTi に送る。読み込んでいなければ何もしない</summary>
        public void Send(string id, int message) => Post(id, message, null);

        public void SendSysEx(string id, byte[] data)
        {
            if (data == null || data.Length == 0) return;
            Post(id, 0, (byte[])data.Clone());
        }

        // 遅延が無ければすぐに送り、あれば送る時刻を決めて待たせる
        private void Post(string id, int message, byte[] sysEx)
        {
            lock (sendSync)
            {
                long now = clock.ElapsedMilliseconds;
                long due = Math.Max(now + delays.GetValueOrDefault(id), lastDue.GetValueOrDefault(id));
                if (due <= now)
                {
                    Dispatch(id, message, sysEx);
                    return;
                }

                lastDue[id] = due;
                pending.Enqueue((id, message, sysEx), (due, order++));

                if (scheduler == null)
                {
                    TimerResolution.Enable();
                    scheduler = new Thread(SchedulerProc) { IsBackground = true, Name = "VstiScheduler" };
                    scheduler.Start();
                }
                Monitor.Pulse(sendSync);
            }
        }

        private void SchedulerProc()
        {
            while (true)
            {
                lock (sendSync)
                {
                    if (pending.Count == 0) Monitor.Wait(sendSync);

                    while (pending.TryPeek(out var m, out var priority) && priority.Due <= clock.ElapsedMilliseconds)
                    {
                        pending.Dequeue();
                        try { Dispatch(m.Id, m.Message, m.SysEx); }
                        catch (Exception ex) { Log.ForcedWrite(ex); }
                    }
                }
                Thread.Sleep(1);
            }
        }

        // sendSync の中で呼ぶ
        private void Dispatch(string id, int message, byte[] sysEx)
        {
            var plugin = Find(id)?.Plugin;
            if (plugin == null) return;

            if (sysEx != null)
            {
                plugin.SendSysEx(sysEx);
                return;
            }

            int status = message & 0xF0;
            int channel = message & 0x0F;
            int data1 = (message >> 8) & 0x7F;
            int data2 = (message >> 16) & 0x7F;

            switch (status)
            {
                case 0x90 when data2 > 0:
                    plugin.SendNoteOn(data1, data2 / 127f, channel);
                    break;
                case 0x80:
                case 0x90:
                    plugin.SendNoteOff(data1, data2 / 127f, channel);
                    break;
                case 0xB0:
                    plugin.SendControlChange(data1, data2 / 127.0, channel: channel);
                    break;
                case 0xC0:
                    plugin.SendProgramChange(data1, channel: channel);
                    break;
                case 0xD0:
                    plugin.SendChannelPressure(data1 / 127.0, channel: channel);
                    break;
                case 0xE0:
                    plugin.SendPitchBend((data1 | (data2 << 7)) / 16383.0, channel: channel);
                    break;
            }
        }

        /// <summary>読み込んでいるすべての VSTi の音を止める</summary>
        public void AllSoundOff()
        {
            lock (sendSync)
            {
                // 送信待ちは捨てる
                pending.Clear();
                lastDue.Clear();

                foreach (var instance in instances)
                {
                    var plugin = instance.Plugin;
                    for (int ch = 0; ch < 16; ch++)
                    {
                        plugin.SendControlChange(64, 0.0, channel: ch);  // Hold Off
                        plugin.SendControlChange(120, 0.0, channel: ch); // All Sound Off
                        plugin.SendControlChange(121, 0.0, channel: ch); // Reset All Controllers
                        plugin.SendPitchBend(0.5, channel: ch);
                    }
                    plugin.AllNotesOff();
                }
            }
        }

        public int Read(Span<float> buffer)
        {
            buffer.Clear();
            lock (sync)
            {
                foreach (var instance in instances)
                    instance.AddTo(buffer);
            }
            return buffer.Length;
        }
    }
}
