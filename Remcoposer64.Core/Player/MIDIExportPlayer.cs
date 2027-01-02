using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.Core.Player
{
    public class MIDIExportPlayer : MusicPlayer
    {
        private class ExportNote
        {
            public MIDITrack Track { get; set; }

            public int Device { get; set; }
            public int Channel { get; set; }
            public int Key { get; set; }

            public long NoteOnTick { get; set; }
            public long NoteOffTick { get; set; }
            public bool NoteOffConfirmed { get; set; } = false;
        }
        public class MIDIExportEvent
        {
            public MIDITrack Track { get; set; }

            public long Tick { get; set; }

            public byte[] Data { get; set; }
        }



        private readonly List<ExportNote> exportNotes = new();
        private readonly List<MIDIExportEvent> exportEvents = new();

        public IReadOnlyList<MIDIExportEvent> ExportEvents => exportEvents;
        private int lastTempoValue = -1;

        // Exportの最大長（仮に1000万Tick）
        private const long MaxExportTicks = 10_000_000;


        public void Export(MIDIProject project, Setting setting)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            if (setting == null)
                throw new ArgumentNullException(nameof(setting));

            // Export用にプロジェクトを複製
            MIDIProject exportProject = new MIDIProject(setting);

            exportProject.Information = project.Information.Clone();
            exportProject.UserExclusive = project.UserExclusive;
            exportProject.Rythm = project.Rythm;

            foreach (var trk in project.Track)
            {
                exportProject.Track.AddLast(trk.Clone());
            }

            // MusicPlayerを初期化（MIDIデバイスは使用しない）
            Initialize(setting, null, null, null, null);

            // Export用データ初期化
            InitializeExport(exportProject);

            // 再生処理を初期化
            PlayMusic(exportProject, null);

            // 全イベントをTick単位で展開
            while (!IsFinished)
            {
                if (frameCounter >= MaxExportTicks)
                {
                    throw new InvalidOperationException(
                        "Export exceeded the maximum allowed Tick count.");
                }

                ProcessFrame(frameCounter);
            }

            // Note Offを統合
            MergeNoteOffEvents();
        }


        // 書き出しでは VSTi のトラックも出力する。ポートは割り当て前のハードウェアの番号を使う
        protected override int DeviceOf(MIDITrack trk)
            => trk.VstiId == null ? trk.PlayOutDevice : Math.Max(trk.OutDevice, 0);

        protected override void SendMIDI(MIDITrack trk, int msg)
        {
            byte status = (byte)(msg & 0xFF);
            byte data1 = (byte)((msg >> 8) & 0xFF);
            byte data2 = (byte)((msg >> 16) & 0xFF);

            int command = status & 0xF0;

            byte[] data;

            if (command == 0xC0 || command == 0xD0)
            {
                // Program Change / Channel Pressure
                data = new byte[]
                {
                    status,
                    data1
                };
            }
            else
            {
                data = new byte[]
                {
                    status,
                    data1,
                    data2
                };
            }

            exportEvents.Add(new MIDIExportEvent
            {
                Track = trk,
                Tick = frameCounter,
                Data = data
            });
        }

        protected override void SendSysExMIDI(MIDITrack trk, byte[] data)
        {
            if (data == null || data.Length == 0)
                return;

            exportEvents.Add(new MIDIExportEvent
            {
                Track = trk,
                Tick = frameCounter,
                Data = (byte[])data.Clone()
            });
        }

        protected override void SendNoteOff(
            int device,
            int channel,
            int note)
        {
            // 未確定のNote Onを検索
            ExportNote target = null;

            for (int i = exportNotes.Count - 1; i >= 0; i--)
            {
                var n = exportNotes[i];

                if (!n.NoteOffConfirmed &&
                    n.Device == device &&
                    n.Channel == channel &&
                    n.Key == note)
                {
                    target = n;
                    break;
                }
            }

            if (target == null)
                return;

            // 実際のNote Off発生Tickで確定
            target.NoteOffTick = frameCounter;
            target.NoteOffConfirmed = true;
        }

        protected override void SendNoteOn(
            MIDITrack trk,
            int channel,
            int key,
            int velocity,
            int gate)
        {
            // Note Onを記録
            int msg = (0x90 | channel)
                | (key << 8)
                | (velocity << 16);

            SendMIDI(trk, msg);

            // Note Offを予約
            exportNotes.Add(new ExportNote
            {
                Track = trk,
                Device = DeviceOf(trk),
                Channel = channel,
                Key = key,
                NoteOnTick = frameCounter,
                NoteOffTick = frameCounter + gate
            });
        }

        public void MergeNoteOffEvents()
        {
            foreach (var note in exportNotes)
            {
                int status = 0x80 | (note.Channel & 0x0F);

                byte[] data =
                {
                    (byte)status,
                    (byte)note.Key,
                    0x00
                };

                exportEvents.Add(new MIDIExportEvent
                {
                    Track = note.Track,
                    Tick = note.NoteOffTick,
                    Data = data
                });
            }

            // Note Offを統合したので予約リストをクリア
            exportNotes.Clear();

            // 絶対Tick順に並べる
            exportEvents.Sort((a, b) => a.Tick.CompareTo(b.Tick));
        }

        protected override void OnTempoChanged(double bpm)
        {
            if (double.IsNaN(bpm) || double.IsInfinity(bpm) || bpm <= 0)
                return;

            double value = 60000000.0 / bpm;

            int microsecondsPerQuarterNote = (int)Math.Clamp(Math.Round(value), 1.0, 16777215.0);

            if (microsecondsPerQuarterNote == lastTempoValue)
                return;

            lastTempoValue = microsecondsPerQuarterNote;

            byte[] data =
            {
                0xFF,
                0x51,
                0x03,
                (byte)((microsecondsPerQuarterNote >> 16) & 0xFF),
                (byte)((microsecondsPerQuarterNote >> 8) & 0xFF),
                (byte)(microsecondsPerQuarterNote & 0xFF)
            };

            exportEvents.Add(new MIDIExportEvent
            {
                Track = null,
                Tick = frameCounter,
                Data = data
            });
        }

        public void InitializeExport(MIDIProject project)
        {
            if (project == null)
                throw new ArgumentNullException(nameof(project));

            // 前回のExport情報をクリア
            exportNotes.Clear();
            exportEvents.Clear();
            lastTempoValue = -1;

            // 初期テンポと拍子はTick 0に記録
            frameCounter = 0;

            // 初期テンポ
            OnTempoChanged(project.Information.Tempo);

            // 初期拍子
            AddTimeSignature(
                project.Information.BeatNum,
                project.Information.BeatDen);
        }
        
        private void AddTimeSignature(int numerator, int denominator)
        {
            if (numerator <= 0 || denominator <= 0)
                return;

            // 分母を2の指数に変換
            int dd = 0;
            int value = denominator;

            while (value > 1)
            {
                value >>= 1;
                dd++;
            }

            byte[] data =
            {
                0xFF,
                0x58,
                0x04,
                (byte)numerator,
                (byte)dd,
                24,
                8
            };

            exportEvents.Add(new MIDIExportEvent
            {
                Track = null,
                Tick = 0,
                Data = data
            });
        }

    }
}