using NAudio.Midi;
using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;

namespace Remcoposer64.Core.Player
{
    public class MusicPlayer : IPlayerChannel
    {
        private Setting _setting;
        private Setting.midiOutInfo[] _midiOutInfo;
        private Setting.midiInInfo[] _midiInInfo;
        private ThrottledMidiOut[] midiOutDevice;
        private MidiIn[] midiInDevice;

        /// <summary>VSTi に割り当てたトラックの送り先</summary>
        public VstiEngine Vsti { get; set; }

        // 演奏を始めた時点のパレット。ハードウェアの後ろに続く番号で扱う
        private List<string> vstiIds = new();
        private int HardwareCount => midiOutDevice?.Length ?? 0;

        // --- 状態 ---
        public int FireFrameProcess { get; set; } = 0;
        public bool IsFinished { get; set; } = true;

        // --- Tempo / Timing ---
        protected int _ppq = 480;               // デフォルトPPQ（後でプロジェクトから取得）
        protected double _bpm = 120;               // 人間が扱うテンポ
        protected bool RelativeTempoChangeSW = false;
        protected double RelativeTempoChangeTargetTempo = 120.0;
        public double RelativeTempoChangeTickSlice = 1.0;

        // テンポを徐々に変化させる長さの表 (添字は TempoEvent の VEL 1～255、単位は 1/48 拍)
        // CVS.EXE Ver 5.06 のテーブルと、それを採用している rcm2smf (shingo45endo) の rcm_converter.js を参考にしている
        private static readonly int[] TempoGradSteps =
        [
              0, 255, 225, 208, 195, 186, 178, 171, 165, 160, 156, 151, 148, 144, 141, 138,
            135, 132, 130, 128, 125, 123, 121, 119, 117, 116, 114, 112, 111, 109, 108, 106,
            105, 104, 102, 101, 100,  99,  98,  96,  95,  94,  93,  92,  91,  90,  89,  88,
             87,  86,  86,  85,  84,  83,  82,  81,  81,  80,  79,  78,  78,  77,  76,  76,
             75,  74,  74,  73,  72,  72,  71,  70,  70,  69,  69,  68,  67,  67,  66,  66,
             65,  65,  64,  64,  63,  63,  62,  62,  61,  61,  60,  60,  59,  59,  58,  58,
             57,  57,  56,  56,  56,  55,  55,  54,  54,  53,  53,  53,  52,  52,  51,  51,
             51,  50,  50,  49,  49,  49,  48,  48,  48,  47,  47,  47,  46,  46,  45,  45,
             45,  44,  44,  44,  43,  43,  43,  42,  42,  42,  42,  41,  41,  41,  40,  40,
             40,  39,  39,  39,  38,  38,  38,  38,  37,  37,  37,  36,  36,  36,  36,  35,
             35,  35,  35,  34,  34,  34,  33,  33,  33,  33,  32,  32,  32,  32,  31,  31,
             31,  31,  30,  30,  30,  30,  29,  29,  29,  29,  29,  28,  28,  28,  28,  27,
             27,  27,  27,  26,  26,  26,  26,  26,  25,  25,  25,  25,  25,  24,  24,  24,
             24,  23,  23,  23,  23,  23,  22,  22,  22,  22,  22,  21,  21,  21,  21,  21,
             20,  20,  20,  20,  20,  20,  19,  19,  19,  19,  19,  18,  18,  18,  18,  18,
             17,  17,  17,  17,  17,  17,  16,  16,  16,  16,  16,  16,  15,  15,  15,  15,
        ];

        // KeyScan の停止が指定された
        protected bool StopRequested = false;

        protected int _meas = 0;
        protected int _step = 0;
        protected int _tick = 0;
        protected int _den = 4;
        protected int _mol = 4;

        private double _currentPpq = 0;       // 現在のPPQ

        protected MIDIProject _project = null;
        // フレーム(Tick)刻みのカウンター
        public long frameCounter;
        // 44100Hz刻みのカウンター
        public long timerCounter = 0;
        public double timerCounterD = 0.0;
        protected int[][][] aryNoteOnTable = null;

        private byte[] RolEx = new byte[11];

        private Dictionary<(int track, int part, int meas), LinkedListNode<MIDIEvent>> measureStartNode = new();
        protected bool hasSolo = false;
        public long SkipFrameCount;
        protected int SkipModeType = 2;

        public virtual void Initialize(
            Setting setting,
            Setting.midiOutInfo[] midiOutInfo, ThrottledMidiOut[] midiOutDevice,
            Setting.midiInInfo[] midiInInfo, MidiIn[] midiInDevice)
        {
            FireFrameProcess = 0;
            IsFinished = true;

            _setting = setting;
            _midiOutInfo = midiOutInfo;
            _midiInInfo = midiInInfo;

            this.midiOutDevice = midiOutDevice;
            this.midiInDevice = midiInDevice;

            _currentPpq = 0;
            RelativeTempoChangeSW = false;
        }

        public void PlayMusic(MIDIProject project, MarkerPoint mp)
        {
            if (project == null) return;

            _project = project;
            _bpm = project.Information.Tempo;
            _ppq = project.Information.TimeBase;

            InitNoteTable(project);

            if (mp != null) SkipFrameCount = mp.Tick;
            else SkipFrameCount = -1;

            // 再生開始
            StartPlayback();
        }

        public void StartPlayback()
        {
            SkipModeType = _setting.player.SkipModeType;

            _currentPpq = 0;
            RelativeTempoChangeSW = false; // 前回の演奏の変化を持ち越さない
            StopRequested = false;

            Remcoposer64.ProjectData.Common.ClearPlayedFlag(_project);

            int minSt = 0;
            foreach (var trk in _project.Track)
            {
                trk.ResetPlayState(); // ポートなどを初期設定に戻す
                minSt = Math.Min(minSt, trk.St);
            }

            frameCounter = minSt;
            timerCounter = 0;
            timerCounterD = 0;
            _meas = 0;
            _step = 0;
            _tick = minSt;
            _den = _project.Information.BeatDen; //初期値をセットする
            _mol = _project.Information.BeatNum; //初期値をセットする


            InitMIDI();
            FireFrameProcess = 0;
            if (SkipFrameCount > 0 && SkipModeType == 0)
            {
                SkipModeONMIDI();
                FireFrameProcess = (int)SkipFrameCount;
            }
            else
                SkipModeOFFMIDI();

            IsFinished = false;

            measureStartNode.Clear();

            Remcoposer64.ProjectData.Common.BuildMeasureStartNode(_project, measureStartNode);
        }


        public void Stop()
        {
            FireFrameProcess = 0;
            IsFinished = true;

            if (_project != null)
                foreach (var trk in _project.Track)
                    trk.ResetPlayState();
        }

        public void UpdateTimer()
        {
            double spd = _setting.player.playSpeed;
            if (SkipFrameCount > 0)
            {
                //spd = 100.0;
                FireFrameProcess++;

                if (SkipModeType == 2)
                {
                    foreach (var midiout in midiOutDevice ?? [])
                    {
                        midiout?.Flush2();
                    }
                }

                return;
            }

            timerCounterD += _setting.player.playSpeed;
            while (timerCounterD >= 1.0)
            {
                timerCounter++;
                timerCounterD -= 1.0;
            }

            // 1frameあたりのppq進行量
            double ppqPerFrame = (_bpm * _ppq) / 60.0 / Common.Common.DATA_SEQUENCE_FREQUENCE * spd;
            // 現在ppqを進める
            _currentPpq += ppqPerFrame;

            // 1ppqに達したらイベント処理フラグを立てる
            FireFrameProcess = 0;
            while (_currentPpq >= 1.0)
            {
                FireFrameProcess++;
                _currentPpq -= 1.0;   // 1ppq消費
            }
        }

        public virtual void ProcessFrame(long seqCounter)
        {
            if (SkipFrameCount > 0)
            {
                SkipFrameCount--;
                if (SkipFrameCount == 0 && SkipModeType == 0) FlushMIDI();
            }

            hasSolo = _project.Track.Any(t => t.Solo);

            UpdateTempo();
            bool zanGT = ProcessNoteOff();
            UpdateTickStepMeas();

            LinkedListNode<MIDITrack> nTrk = _project.Track.First;
            bool playedAllTracks = true;
            while (nTrk != null)
            {
                ProcessFrameTrack(nTrk, ref playedAllTracks);
                nTrk = nTrk.Next;
            }

            if (StopRequested)
            {
                FinishByStop();
            }
            else if (playedAllTracks && !zanGT)
            {
                _project.Information.Played = true;
                IsFinished = true;

                // 終了時のチェック
                foreach (var trk in _project.Track)
                {
                    if (trk.LoopStack.Count > 0)
                        Log.Write(LogLevel.Warning, $"Track:{trk.Number + 1} An inconsistency has occurred with the loop command.");
                }

            }

            frameCounter++;
        }

        protected virtual void ProcessFrameTrack(LinkedListNode<MIDITrack> nTrk, ref bool playedAllTracks)
        {
            MIDITrack trk = nTrk.Value;
            if (trk.Played)
            {
                return;
            }

            playedAllTracks = false;

            LinkedListNode<MIDIPart> nPrt = nTrk.Value.Part.First;
            bool playedAllParts = true;
            while (nPrt != null)
            {
                trk.CurrentPart = nPrt;
                if (!ProcessFramePart(trk, nPrt, ref playedAllParts)) break;
                nPrt = nPrt.Next;
            }
            if (playedAllParts) trk.Played = true;

        }

        protected virtual bool ProcessFramePart(MIDITrack trk, LinkedListNode<MIDIPart> nPrt, ref bool playedAllParts)
        {
            MIDIPart prt = nPrt.Value;

            // 初期化（イベント開始前）
            if (prt.CurrentEventFrame == -1)
            {
                prt.CurrentEventFrame = prt.StartTick;
                prt.CurrentEvent = prt.Event.First;
            }
            if (prt.CurrentEvent == null) return true;

            playedAllParts = false;

            if (frameCounter < prt.CurrentEventFrame + trk.St) return false;
            while (prt.CurrentEvent != null && !StopRequested)
            {
                MIDIEvent evt = prt.CurrentEvent.Value;

                if (frameCounter < prt.CurrentEventFrame + trk.St)
                    return false;

                prt.CurrentEvent = PlayEvent(trk, nPrt, prt.CurrentEvent);
                prt.CurrentEventFrame += evt.ST;
            }

            return true;
        }

        /// <summary>
        /// 鳴っている音を消して演奏を終える (KeyScan の停止)
        /// </summary>
        protected void FinishByStop()
        {
            if (aryNoteOnTable != null)
            {
                for (int device = 0; device < aryNoteOnTable.Length; device++)
                    for (int ch = 0; ch < aryNoteOnTable[device].Length; ch++)
                        for (int note = 0; note < MidiNoteCount; note++)
                        {
                            if (aryNoteOnTable[device][ch][note] <= 0) continue;

                            aryNoteOnTable[device][ch][note] = 0;
                            SendNoteOff(device, ch, note);
                        }
            }

            _project.Information.Played = true;
            IsFinished = true;
        }

        protected void UpdateTempo()
        {
            if (!RelativeTempoChangeSW) return;

            double RelativeTempoChangeNowTempo = _bpm;
            RelativeTempoChangeNowTempo += RelativeTempoChangeTickSlice * 1;// Tick.Sabun;
            if (
                (RelativeTempoChangeTickSlice > 0.0 && RelativeTempoChangeNowTempo >= RelativeTempoChangeTargetTempo)
                || (RelativeTempoChangeTickSlice < 0.0 && RelativeTempoChangeNowTempo <= RelativeTempoChangeTargetTempo)
                )
            {
                RelativeTempoChangeSW = false;
                RelativeTempoChangeNowTempo = RelativeTempoChangeTargetTempo;
            }

            _bpm = RelativeTempoChangeNowTempo;
            OnTempoChanged(_bpm);
        }

        protected void UpdateTickStepMeas()
        {
            _tick++;
            if (_tick >= _ppq * (4.0 / _den))
            {
                _tick = 0;
                _step++;
                if (_step >= _mol)
                {
                    _step = 0;
                    _meas++;
                }
            }
        }

        private void InitMIDI()
        {
            if (midiOutDevice == null) return;
            foreach (var midiout in midiOutDevice)
            {
                midiout?.Init();
            }
        }

        private void SkipModeONMIDI()
        {
            if (midiOutDevice == null) return;
            foreach (var midiout in midiOutDevice)
            {
                midiout?.SkipModeOn(_setting.player.QuickMeasure);
            }
        }
        protected void SkipModeOFFMIDI()
        {
            if (midiOutDevice == null) return;
            foreach (var midiout in midiOutDevice)
            {
                midiout?.SkipModeOff();
            }
        }

        protected void FlushMIDI()
        {
            int maxCount = 0;
            foreach (var midiout in midiOutDevice ?? [])
            {
                int n = 0;
                n = (midiout == null ? 0 : midiout.FlushMIDI());
                maxCount = Math.Max(n, maxCount);
            }
            Thread.Sleep(maxCount);// * 5);
        }

        protected void FlushMIDI(int outDevice,int outChannel)
        {
            if (midiOutDevice == null) return;
            int maxCount = 0;
            ThrottledMidiOut midiout = null;
            midiout = outDevice >= 0 && outDevice < midiOutDevice.Length ? midiOutDevice[outDevice] : null;
            int n = 0;
            n = (midiout == null ? 0 : midiout.FlushMIDI(outChannel));
            maxCount = Math.Max(n, maxCount);

            Thread.Sleep(maxCount);// * 5);
            //Thread.Sleep(1000+maxCount * 3);
        }

        // ノートの管理に使う出力先の番号。VSTi はハードウェアの後ろの番号になる。-1 は出力なし
        protected virtual int DeviceOf(MIDITrack trk)
        {
            if (trk.VstiId != null)
            {
                int index = vstiIds.IndexOf(trk.VstiId);
                return index < 0 ? -1 : HardwareCount + index;
            }

            // 存在しないポートが VSTi の番号と重ならないようにする
            int device = trk.PlayOutDevice;
            return vstiIds.Count > 0 && device >= HardwareCount ? -1 : device;
        }

        protected void InitNoteTable(MIDIProject project)
        {
            vstiIds = project.VstiPalette.Select(v => v.Id).ToList();

            int count = Math.Max(project.Information.MaxLengthMIDIOut, HardwareCount + vstiIds.Count);
            foreach (var trk in project.Track)
                count = Math.Max(count, trk.OutDevice + 1);

            aryNoteOnTable = new int[count][][];
            for (int i = 0; i < count; i++)
            {
                aryNoteOnTable[i] = new int[16][];
                for (int j = 0; j < 16; j++)
                {
                    aryNoteOnTable[i][j] = new int[128];
                }
            }
        }

        private void SendToDevice(int device, int msg)
        {
            if (device < 0) return;

            if (device >= HardwareCount)
            {
                int index = device - HardwareCount;
                if (index < vstiIds.Count) Vsti?.Send(vstiIds[index], msg);
                return;
            }

            midiOutDevice[device]?.Send(msg);
        }

        protected virtual void SendMIDI(MIDITrack trk, int msg)
        {
            SendToDevice(DeviceOf(trk), msg);
        }

        protected virtual void SendSysExMIDI(MIDITrack trk, byte[] data)
        {
            int device = DeviceOf(trk);
            if (device < 0) return;

            if (device >= HardwareCount)
            {
                int index = device - HardwareCount;
                if (index < vstiIds.Count) Vsti?.SendSysEx(vstiIds[index], data);
                return;
            }

            midiOutDevice[device]?.SendSysEx(data);
        }

        protected virtual void OnTempoChanged(double bpm)
        {
        }


        protected virtual void SendNoteOn(
            MIDITrack trk,
            int channel,
            int key,
            int velocity,
            int gate)
        {
            int msg = (0x90 | channel)
                | (key << 8)
                | (velocity << 16);

            SendMIDI(trk, msg);
        }

        protected virtual void SendNoteOff(int device, int channel, int note)
        {
            int status = 0x80 | channel;
            int msg = status | (note << 8);

            SendToDevice(device, msg);
        }

        protected LinkedListNode<MIDIEvent> PlayEvent(MIDITrack trk, LinkedListNode<MIDIPart> nPrt, LinkedListNode<MIDIEvent> nEvt)
        {
            MIDIPart prt = nPrt.Value;
            MIDIEvent evt = nEvt.Value;

            //ThrottledMidiOut midiOut = null;
            //if (midiOutDevice == null) return nEvt.Next;
            //if (trk.OutDevice < 0 || trk.OutDevice >= midiOutDevice.Length) return nEvt.Next;

            //midiOut = midiOutDevice[trk.OutDevice];

            int? channel = trk.PlayOutChannel;
            int transpose = trk.Key ?? 0;
            bool audible = (hasSolo ? trk.Solo : !trk.Mute) && !trk.PlayMute;
            bool send1 = audible;
            bool send2 = true;
            if (_setting.player.RCPMuteMode == true)
            {
                send2 = audible;
            }

            switch (evt.Type)
            {
                case MIDIEventType.NoteON:
                    {
                        if (channel != null)
                        {
                            MIDINoteEvent nevt = (MIDINoteEvent)evt;
                            int ch = (int)(channel & 0x0F);

                            byte key = (byte)Math.Clamp(
                                nevt.KeyNumber + transpose, 0, 127);

                            int device = DeviceOf(trk);
                            if (device >= 0
                                && device < aryNoteOnTable.Length
                                && aryNoteOnTable[device][ch][key] == 0
                                && send1
                                && nevt.GT > 0
                                && SkipFrameCount < 1)
                            {
                                SendNoteOn(
                                    trk,
                                    ch,
                                    key,
                                    nevt.Vel,
                                    nevt.GT);
                            }

                            if (nevt.GT != 0 && nevt.Vel != 0)
                                SetNoteTable(DeviceOf(trk), ch, key, nevt.GT);
                        }
                        break;
                    }

                case MIDIEventType.NoteOff:
                    {
                        if (channel != null)
                        {
                            MIDINoteEvent nevt = (MIDINoteEvent)evt;
                            int ch = (int)(channel & 0x0F);

                            int status = 0x80 | ch;

                            byte key = (byte)Math.Clamp(
                                nevt.KeyNumber + transpose,
                                0,
                                127);

                            int msg = status
                                + (key << 8)
                                + (nevt.Vel << 16);

                            if (send2)
                                //midiOut?.Send(msg);
                                SendMIDI(trk, msg);
                        }
                        break;
                    }

                case MIDIEventType.MetaTempo:
                    {
                        MIDITempoEvent tevt = (MIDITempoEvent)evt;

                        if (!tevt.RelativeTempoChange)
                        {
                            double bpm = tevt.TempoValue;
                            _bpm = bpm;
                            RelativeTempoChangeSW = false; // 変化中なら打ち切る

                            OnTempoChanged(_bpm);

                            Common.Log.Write(
                                LogLevel.Debug,
                                $"Tempo Change: {bpm} BPM");
                        }
                        else
                        {
                            int Tempo = tevt.TempoValue; // 目標テンポ (BPM)

                            if (Tempo < 10)
                                Tempo = 10;

                            // 表の長さ (1/48 拍単位) を tick に直し、その間で目標まで直線的に変化させる
                            int vel = Math.Clamp(tevt.RelativeTempoChangeValue, 1, 255);
                            double gradTicks = TempoGradSteps[vel] * _ppq / 48.0;
                            double s = (Tempo - _bpm) / gradTicks;

                            RelativeTempoChangeTargetTempo = Tempo;
                            RelativeTempoChangeTickSlice = s; // 下げる時は負の値になる

                            RelativeTempoChangeSW = s != 0.0;
                            Common.Log.Write(LogLevel.Debug, $"Tempo Change ( Relative ) : {Tempo} BPM   TickSlice : {RelativeTempoChangeTickSlice}");
                        }

                        break;
                    }

                case MIDIEventType.ControlChange:
                    {
                        if (channel != null)
                        {
                            MIDIControlChangeEvent cevt = (MIDIControlChangeEvent)evt;
                            int ch = (int)(channel & 0x0F);

                            int status = 0xB0 | ch; // CC
                            int msg = status
                                      + (cevt.ControllerNumber << 8)
                                      + (cevt.ControllerValue << 16);

                            if (send2)
                            {
                                //midiOut?.Send(msg);
                                SendMIDI(trk, msg);
                            }
                        }
                        break;
                    }

                case MIDIEventType.ProgramChange:
                    {
                        if (channel != null)
                        {
                            MIDIProgramChangeEvent cevt = (MIDIProgramChangeEvent)evt;
                            int ch = (int)(channel & 0x0F);

                            int status = 0xC0 | ch; // ProgramChange
                            int msg = status
                                      + (cevt.ProgramNumber << 8);

                            if (send2)
                            {
                                //midiOut?.Send(msg);
                                SendMIDI(trk, msg);
                            }
                        }
                        break;
                    }

                case MIDIEventType.PitchBend:
                    {
                        if (channel != null)
                        {
                            MIDIPitchBendEvent pevt = (MIDIPitchBendEvent)evt;
                            int ch = (int)(channel & 0x0F);

                            int raw = pevt.PitchValue;   // 0〜16383

                            int lsb = raw & 0x7F;
                            int msb = (raw >> 7) & 0x7F;

                            int status = 0xE0 | ch; // PitchBend
                            int msg = status
                                      + (lsb << 8)
                                      + (msb << 16);

                            if (send2)
                            {
                                //midiOut?.Send(msg);
                                SendMIDI(trk, msg);
                            }
                        }
                        break;
                    }

                case MIDIEventType.KeyAfterTouch:
                    {
                        if (channel != null)
                        {
                            MIDIPolyphonicKeyPressureEvent aevt = (MIDIPolyphonicKeyPressureEvent)evt;
                            int ch = (int)(channel & 0x0F);

                            int status = 0xA0 | ch; // Polyphonic Key Pressure
                            int msg = status
                                      + (aevt.KeyNumber << 8)
                                      + (aevt.PressureValue << 16);

                            if (send2)
                            {
                                //midiOut?.Send(msg);
                                SendMIDI(trk, msg);
                            }
                        }
                        break;
                    }

                case MIDIEventType.ChannelAfterTouch:
                    {
                        if (channel != null)
                        {
                            MIDIChannelPressureEvent cevt = (MIDIChannelPressureEvent)evt;
                            int ch = (int)(channel & 0x0F);

                            int status = 0xD0 | ch; // Channel Pressure
                            int msg = status
                                      + (cevt.PressureValue << 8); // data2 は使わないので 0

                            if (send2)
                            {
                                //midiOut?.Send(msg);
                                SendMIDI(trk, msg);
                            }
                        }
                        break;
                    }

                case MIDIEventType.SysExF0:
                    {
                        MIDISysExEvent sevt = (MIDISysExEvent)evt;
                        if (send2)
                            //SendSysEx(midiOut, sevt.Data, sevt.GT, sevt.VEL, channel);
                            SendSysEx(trk, sevt.Data, sevt.GT, sevt.VEL, channel);
                        break;
                    }

                case MIDIEventType.RolandDevice:
                    {
                        MIDIRolandDeviceEvent sevt = (MIDIRolandDeviceEvent)evt;

                        trk.RolandDev_gt = sevt.RolandDev_gt;
                        trk.RolandDev_vel = sevt.RolandDev_vel;
                        break;
                    }

                case MIDIEventType.RolandBase:
                    {
                        MIDIRolandBaseEvent sevt = (MIDIRolandBaseEvent)evt;

                        trk.RolandBase_gt = sevt.RolandBase_gt;
                        trk.RolandBase_vel = sevt.RolandBase_vel;
                        break;
                    }

                case MIDIEventType.RolandPara:
                    {
                        MIDIRolandParaEvent sevt = (MIDIRolandParaEvent)evt;

                        trk.RolandPara_gt = sevt.RolandPara_gt;
                        trk.RolandPara_vel = sevt.RolandPara_vel;

                        RolEx[0] = 0xF0;
                        RolEx[1] = 0x41;
                        RolEx[2] = trk.RolandDev_gt;
                        RolEx[3] = trk.RolandDev_vel;
                        RolEx[4] = 0x12;
                        RolEx[5] = trk.RolandBase_gt;
                        RolEx[6] = trk.RolandBase_vel;
                        RolEx[7] = trk.RolandPara_gt;
                        RolEx[8] = trk.RolandPara_vel;
                        RolEx[9] = (byte)((128 - ((trk.RolandBase_gt + trk.RolandBase_vel + trk.RolandPara_gt + trk.RolandPara_vel) % 128)) & 0x7f);
                        RolEx[10] = 0xF7;
                        if (send2)
                        {
                            //midiOut?.SendSysEx(RolEx);
                            SendSysExMIDI(trk, RolEx);
                        }
                        break;
                    }

                case MIDIEventType.YamahaDevice:
                    {
                        MIDIYamahaDeviceEvent sevt = (MIDIYamahaDeviceEvent)evt;

                        trk.YamahaDev_gt = sevt.YamahaDev_gt;
                        trk.YamahaDev_vel = sevt.YamahaDev_vel;
                        break;
                    }

                case MIDIEventType.YamahaBase:
                    {
                        MIDIYamahaBaseEvent sevt = (MIDIYamahaBaseEvent)evt;

                        trk.YamahaBase_gt = sevt.YamahaBase_gt;
                        trk.YamahaBase_vel = sevt.YamahaBase_vel;
                        break;
                    }

                case MIDIEventType.YamahaPara:
                    {
                        MIDIYamahaParaEvent sevt = (MIDIYamahaParaEvent)evt;

                        // F0 43 dev model baseH baseM gt vel sum F7 (rcm2smf の YamPara と同じ形式)
                        int sum = trk.YamahaBase_gt + trk.YamahaBase_vel + sevt.YamahaPara_gt + sevt.YamahaPara_vel;
                        byte[] yamEx =
                        [
                            0xF0,
                            0x43,
                            trk.YamahaDev_gt,
                            trk.YamahaDev_vel,
                            trk.YamahaBase_gt,
                            trk.YamahaBase_vel,
                            sevt.YamahaPara_gt,
                            sevt.YamahaPara_vel,
                            (byte)((128 - (sum % 128)) & 0x7F),
                            0xF7
                        ];
                        if (send2)
                        {
                            //midiOut?.SendSysEx(yamEx);
                            SendSysExMIDI(trk, yamEx);
                        }
                        break;
                    }

                case MIDIEventType.XGPara:
                    {
                        MIDIXGParaEvent sevt = (MIDIXGParaEvent)evt;

                        // F0 43 dev model baseH baseM gt vel F7 (チェックサムなし)
                        byte[] xgEx =
                        [
                            0xF0,
                            0x43,
                            trk.YamahaDev_gt,
                            trk.YamahaDev_vel,
                            trk.YamahaBase_gt,
                            trk.YamahaBase_vel,
                            sevt.YamahaPara_gt,
                            sevt.YamahaPara_vel,
                            0xF7
                        ];
                        if (send2)
                        {
                            //midiOut?.SendSysEx(xgEx);
                            SendSysExMIDI(trk, xgEx);
                        }
                        break;
                    }

                case MIDIEventType.OutSideProc:
                    {
                        // 外部コマンドは実行しない (ログだけ出して時間を進める)
                        MIDIExtCmdEvent xevt = (MIDIExtCmdEvent)evt;
                        Common.Log.Write(
                            LogLevel.Warning,
                            $"Track {trk.Number + 1}: External command is not executed: {MIDIExtCmdEvent.GetKindName(xevt.Kind)} {xevt.Command}");
                        break;
                    }

                case MIDIEventType.KeyScan:
                    {
                        int code = ((MIDIKeyScanEvent)evt).KeyCode;
                        string action = $"{code} {MIDIKeyScanEvent.GetActionName(code)}";

                        switch (code)
                        {
                            case 23: // 演奏停止。途中からの演奏で読み飛ばしている間は無視する
                                if (SkipFrameCount <= 0) StopRequested = true;
                                break;

                            case 61: // このコマンドがあるトラックのミュートを切り替える
                                trk.PlayMute = !trk.PlayMute;
                                break;

                            case 32:
                            case >= 33 and <= 40:
                            case >= 48 and <= 57: // 画面の切り替え
                                Common.Log.Write(
                                    LogLevel.Warning,
                                    $"Track {trk.Number + 1}: KeyScan is not supported: {action}");
                                break;

                            default:
                                Common.Log.Write(
                                    LogLevel.Error,
                                    $"Track {trk.Number + 1}: KeyScan is not implemented (T.B.D.): {action}");
                                break;
                        }
                        break;
                    }

                case MIDIEventType.KeyChange:
                    // 調号の情報なので、演奏では何もしない
                    break;

                case MIDIEventType.MIDICh:
                    {
                        // 0:出力なし、1～16:ポートA、17～32:ポートB (rcm2smf と同じ)
                        int no = ((MIDIMidiChEvent)evt).ChannelNumber - 1;
                        if (no < 0)
                        {
                            trk.PlayOutChannel = null;
                        }
                        else
                        {
                            trk.PlayOutChannel = no % 16;
                            trk.PlayOutDevice = no / 16;
                        }
                        break;
                    }

                case MIDIEventType.SameMeas:
                    {
                        if (trk.SameMeasStack.Count > 0)
                        {
                            return trk.SameMeasStack.Pop();
                        }

                        bool first = true;

                        while (evt.Type == MIDIEventType.SameMeas)
                        {
                            var sevt = (MIDISameMeasEvent)evt;
                            int target = sevt.RepeatMeas;

                            var key = (trk.Number, prt.Number, target);

                            if (!measureStartNode.TryGetValue(key, out var jumpNode))
                                break;

                            if (jumpNode.Value.Type == MIDIEventType.BarLine)
                            {
                                return nEvt.Next;
                            }

                            if (jumpNode.Value.Type == MIDIEventType.SameMeas)
                            {
                                if (nEvt == jumpNode)
                                {
                                    Log.Write(
                                        LogLevel.Error,
                                        $"MusicPlayer.cs: same measureEvent: Self-reference Case 4 : Part Name:{prt.Name} Event:{((MIDISameMeasEvent)nEvt.Value).RepeatMeas}");

                                    break;
                                }

                                if (first)
                                    trk.SameMeasStack.Push(nEvt.Next);

                                first = false;

                                nEvt = jumpNode;
                                evt = jumpNode.Value;
                                continue;
                            }

                            if (first)
                                trk.SameMeasStack.Push(nEvt.Next);

                            return jumpNode;
                        }

                        break;
                    }
                case MIDIEventType.BarLine:
                    {
                        if (trk.SameMeasStack.Count > 0)
                        {
                            return trk.SameMeasStack.Pop();
                        }

                        //MIDIBarLineEvent ble = (MIDIBarLineEvent)evt;
                        //if (ble.BeatNum != 0 || ble.BeatDen != 0)
                        //{
                        //    _mol = ble.BeatNum;
                        //    _den = ble.BeatDen;
                        //}

                        break;
                    }
                case MIDIEventType.MetaEndOfTrack:
                    {
                        if (trk.SameMeasStack.Count > 0)
                        {
                            return trk.SameMeasStack.Pop();
                        }
                        break;
                    }

                case MIDIEventType.LoopStart:
                    {
                        trk.LoopStack.Push((nEvt.Next, null));
                        break;
                    }

                case MIDIEventType.LoopEnd:
                    {
                        if (trk.LoopStack.Count > 0)
                        {
                            var (levt, lcnt) = trk.LoopStack.Pop();
                            MIDILoopEndEvent leEvt = (MIDILoopEndEvent)evt;
                            if (lcnt == null)
                            {
                                lcnt = leEvt.LoopCounter;
                            }

                            lcnt--;

                            if (lcnt > 0)
                            {
                                trk.LoopStack.Push((levt, lcnt));
                                return levt;
                            }
                        }
                        else
                        {
                            Log.Write(LogLevel.Warning, $"Track:{trk.Number + 1} An inconsistency has occurred with the loop command.");
                        }
                        break;
                    }

                case MIDIEventType.BankProgramL:
                    {
                        if (channel != null)
                        {
                            MIDIBankProgramLEvent bevt = (MIDIBankProgramLEvent)evt;
                            int ch = (int)(channel & 0x0F);
                            if (send2)
                            {
                                // MSB(CC0)=0, LSB(CC32)=バンク番号, Program Change (rcm2smf と同じ)
                                SendMIDI(trk, (0xB0 | ch) + (0 << 8) + (0 << 16));
                                SendMIDI(trk, (0xB0 | ch) + (32 << 8) + (bevt.ControlChange << 16));
                                SendMIDI(trk, (0xC0 | ch) + (bevt.ProgramNumber << 8));
                            }
                        }
                        break;
                    }

                case MIDIEventType.BankProgram:
                    {
                        if (channel != null)
                        {
                            MIDIBankProgramEvent bevt = (MIDIBankProgramEvent)evt;
                            int ch = (int)(channel & 0x0F);

                            int status;
                            int msg;

                            status = 0xB0 | ch; // CC
                            msg = status
                                      + (0 << 8)
                                      + (bevt.ControlChange << 16);

                            if (send2)
                            {
                                //midiOut?.Send(msg);
                                SendMIDI(trk, msg);
                            }

                            status = 0xC0 | ch; // ProgramChange
                            msg = status
                                      + (bevt.ProgramNumber << 8);
                            if (send2)
                            {
                                //midiOut?.Send(msg);
                                SendMIDI(trk, msg);
                            }

                        }
                        break;
                    }

                case MIDIEventType.Memo:
                    {
                        trk.Memo = ((MIDIMemoEvent)evt).Text;
                        trk.MemoWait = 60;
                        Common.Log.Write(LogLevel.Information, $"Track {trk.Number + 1}:Memo:{((MIDIMemoEvent)evt).Text}");
                        break;
                    }

                case MIDIEventType.MetaLyric:
                    {
                        //trk.Memo = ((MIDIMemoEvent)evt).Text;
                        //trk.MemoWait = 60;
                        //Common.Log.Write(LogLevel.Information, $"Track {trk.Number + 1}:Memo:{((MIDIMemoEvent)evt).Text}");
                        break;
                    }

                case MIDIEventType.MetaMarker:
                    {
                        ;//演奏中のMetaMarkerは 何もしない
                        break;
                    }

                case MIDIEventType.UserExclusive1:
                case MIDIEventType.UserExclusive2:
                case MIDIEventType.UserExclusive3:
                case MIDIEventType.UserExclusive4:
                case MIDIEventType.UserExclusive5:
                case MIDIEventType.UserExclusive6:
                case MIDIEventType.UserExclusive7:
                case MIDIEventType.UserExclusive8:
                    {
                        MIDIUsrExEvent sevt = (MIDIUsrExEvent)evt;
                        int no = sevt.Type - MIDIEventType.UserExclusive1;
                        byte[] dat = no < _project.UserExclusive.Count ? _project.UserExclusive[no].Exclusive : null;
                        if (send2 && dat != null)
                            //SendSysEx(midiOut, dat, sevt.GT, sevt.VEL, channel);
                            SendSysEx(trk, dat, sevt.GT, sevt.VEL, channel);
                        break;
                    }

                case MIDIEventType.MetaPortPrefix:
                    {
                        MIDIPortPrefixEvent pfe = (MIDIPortPrefixEvent)evt;
                        trk.PlayOutDevice = pfe.PortNumber;
                        break;
                    }

                case MIDIEventType.MetaSequencerSpecific:
                    {
                        //参考URL: https://moondoldo.com/wordpress/?p=14483#%E8%B5%B7%E5%8B%95%E3%81%A8%E8%A8%AD%E5%AE%9A
                        if (evt.MIDIMessage.Length > 5
                            && evt.MIDIMessage[1] == 0x04
                            && evt.MIDIMessage[2] == 0x43
                            && evt.MIDIMessage[3] == 0x00
                            && evt.MIDIMessage[4] == 0x01)
                        {
                            //YAMAHA独自のMIDIポート指定
                            trk.PlayOutDevice = evt.MIDIMessage[5];
                        }
                        else
                        {
                            Common.Log.Write(LogLevel.Warning, $" MusicPlayer.cs : Unknown MetaSequencerSpecific");
                        }
                        break;
                    }

                default:
                    {
                        Common.Log.Write(
                            LogLevel.Warning,
                            $" MusicPlayer.cs : TBD {evt.Type}");
                        break;
                    }
            }

            return nEvt.Next;

        }

        //private void SendSysEx(ThrottledMidiOut midiOut, byte[] dat, byte GT, byte Vel, int? trkOutChannel)
        private void SendSysEx(
            MIDITrack trk,
            byte[] dat,
            byte GT,
            byte Vel,
            int? trkOutChannel)
        {
            List<byte> buf = new List<byte>();

            int j = 0;
            int chksum = 0;
            bool err = false;

            while (j < dat.Length)
            {
                byte? n = dat[j++];

                switch (n)
                {
                    case 0x80:
                        n = GT;
                        break;
                    case 0x81:
                        n = Vel;
                        break;
                    case 0x82:
                        // OutChannelが指定されていないトラックにも関わらず0x82が指定されているExはエラーとして送信しない
                        if (trkOutChannel == null)
                        {
                            Log.Write(LogLevel.Error, "A SysEx with the value 0x82 was detected, even though no OutChannel was specified for that track; therefore, it was not sent.");
                            err = true;
                        }
                        else
                            n = (byte)trkOutChannel;
                        break;
                    case 0x83:
                        chksum = 0;
                        n = null;
                        break;
                    case 0x84:
                        n = (byte)(128 - (chksum % 128));
                        break;
                }

                if (n != null)
                {
                    buf.Add((byte)n);
                    chksum += (byte)n;
                }

                if (n == 0xf7) break;
            }


            // SysEx はそのまま送る
            if (!err)
            {
                byte[] ary = buf.ToArray();
                //midiOut?.SendSysEx(ary);
                SendSysExMIDI(trk, ary);
            }

        }

        private void ResetPlayedFlagsForMeasure(LinkedListNode<MIDIEvent> jumpNode)
        {
            var nEvt = jumpNode;
            do
            {
                nEvt = nEvt.Next;
            } while (nEvt.Value.Type != MIDIEventType.BarLine
            && nEvt.Value.Type != MIDIEventType.SameMeas);
        }


        private void SetNoteTable(int device, int channel, int key, long gate)
        {
            if (aryNoteOnTable == null) return;
            if (device < 0 || device >= aryNoteOnTable.Length) return;

            aryNoteOnTable[device][channel][key] = (int)gate;
        }

        private const int MidiNoteCount = 128;

        protected bool ProcessNoteOff()
        {
            if (aryNoteOnTable == null) return false;
            //if (midiOutDevice == null) return false;

            bool ret = false;

            for (int device = 0; device < aryNoteOnTable.Length; device++)
            {
                //if (device >= midiOutDevice.Length)
                //    continue;

                //var midiOut = midiOutDevice[device];
                //if (midiOut == null)
                //    continue;

                var deviceTable = aryNoteOnTable[device];

                for (int ch = 0; ch < deviceTable.Length; ch++)
                {
                    var table = deviceTable[ch];
                    //int status = 0x80 | ch;

                    for (int note = 0; note < MidiNoteCount; note++)
                    {
                        int gate = table[note];
                        if (gate <= 0)
                            continue;

                        gate--;
                        table[note] = gate;

                        if (gate > 0)
                        {
                            ret = true;
                            continue;
                        }

                        //midiOut.Send(status | (note << 8));
                        SendNoteOff(device, ch, note);
                    }
                }
            }

            return ret;
        }

        internal int GetTempo()
        {
            if (_project == null || _project.Information == null) return -1;
            return (int)_bpm;
        }

        internal int GetBaseTempo()
        {
            if (_project == null || _project.Information == null) return -1;
            return _project.Information.Tempo;
        }

        internal int GetBeatDen()
        {
            if (_project == null || _project.Information == null) return -1;
            return _den;
        }

        internal int GetBeatMol()
        {
            if (_project == null || _project.Information == null) return -1;
            return _mol;
        }

        internal long GetTimeMSec()
        {
            if (_project == null || _project.Information == null) return -1;
            // 44100Hz → 秒 → ミリ秒
            double sec = (double)timerCounter / Common.Common.DATA_SEQUENCE_FREQUENCE;
            return (long)(sec * 1000.0);
        }

        internal int GetMeas()
        {
            return _meas;
        }

        internal int GetStep()
        {
            return _step;
        }

        internal int GetTick()
        {
            return _tick;
        }

        internal long GetFrameCounter()
        {
            return frameCounter;
        }

        public virtual RmPlayer.PlayerState GetState()
        {
            return IsFinished ? RmPlayer.PlayerState.Stopped : RmPlayer.PlayerState.Processing;
        }

        internal MIDIProject GetPlayingProject()
        {
            return _project;
        }

        internal void SetFirstFrame()
        {
            frameCounter = 0;
            timerCounter = 0;
            timerCounterD = 0;
            _meas = 0;
            _step = 0;
            _tick = 0;
            Remcoposer64.ProjectData.Common.ClearPlayedFlag(_project);
        }
    }

}