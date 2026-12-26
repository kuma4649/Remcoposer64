using Remcoposer64.Common;
using Remcoposer64.Core.Player;
using Remcoposer64.ProjectData;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace Remcoposer64.Core
{
    public class ExportStandardMIDI : Exporter
    {

        private string fileName;

        /// <summary>
        /// 0 : Format 0
        /// 1 : Format 1
        /// </summary>
        private int fileType;
        private Setting setting;
        private MIDIProject currentProject;

        public ExportStandardMIDI(string fileName, int fileType, Setting setting, MIDIProject currentProject)
        {
            this.fileName = fileName;
            this.fileType = fileType;
            this.setting = setting;
            this.currentProject = currentProject;
        }

        public override bool Save()
        {
            try
            {
                MIDIExportPlayer player = new MIDIExportPlayer();

                // イベント展開
                player.Export(currentProject, setting);

                // 最小Tickを取得
                long minTick = player.ExportEvents.Min(e => e.Tick);

                // 負数のTickがある場合、全体を補正
                if (minTick < 0)
                {
                    foreach (var ev in player.ExportEvents)
                    {
                        ev.Tick -= minTick;
                    }
                }

                // トラック構成
                var tracks = BuildTracks(player.ExportEvents);

                if (tracks.Count > ushort.MaxValue)
                    throw new InvalidOperationException(
                        "Too many MIDI tracks.");

                using FileStream fs = new FileStream(
                    fileName,
                    FileMode.Create,
                    FileAccess.Write);

                using BinaryWriter writer = new BinaryWriter(fs);

                // MThd
                WriteHeader(writer, (ushort)tracks.Count);

                // MTrk
                foreach (var track in tracks)
                {
                    WriteTrack(writer, track);
                }

                writer.Flush();

                Log.Write(
                    LogLevel.Information,
                    $"SMF Export: {player.ExportEvents.Count} events, " +
                    $"{tracks.Count} tracks written.");

                return true;
            }
            catch (Exception ex)
            {
                Log.ForcedWrite(ex);
                return false;
            }
        }

        private void WriteHeader(BinaryWriter writer, ushort trackCount)
        {
            // MThd
            writer.Write(Encoding.ASCII.GetBytes("MThd"));

            // ヘッダーサイズ（6バイト）
            Common.Common.WriteUInt32BE(writer, 6);

            // SMF Format (0 or 1)
            Common.Common.WriteUInt16BE(writer, (ushort)fileType);

            // トラック数
            Common.Common.WriteUInt16BE(writer, trackCount);

            // 分解能（TPQN）
            Common.Common.WriteUInt16BE(writer, (ushort)currentProject.Information.TimeBase);
        }

        private List<List<MIDIExportPlayer.MIDIExportEvent>> BuildTracks(IReadOnlyList<MIDIExportPlayer.MIDIExportEvent> events)
        {
            var tracks = new List<List<MIDIExportPlayer.MIDIExportEvent>>();

            if (fileType == 0)
            {
                // Format 0：全イベントを1トラックに統合
                tracks.Add(events.OrderBy(e => e.Tick).ToList());
            }
            else
            {
                // Format 1：コンダクタートラック
                tracks.Add(
                    events
                        .Where(e => e.Track == null)
                        .OrderBy(e => e.Tick)
                        .ToList());

                // 各MIDIトラック
                foreach (var trk in currentProject.Track)
                {
                    int trackNumber = trk.TrackNumber;

                    var trackEvents = events
                        .Where(e =>
                            e.Track != null &&
                            e.Track.TrackNumber == trackNumber)
                        .OrderBy(e => e.Tick)
                        .ToList();

                    tracks.Add(trackEvents);
                }
            }

            return tracks;
        }

        private void WriteTrack(BinaryWriter writer, List<MIDIExportPlayer.MIDIExportEvent> events)
        {
            // トラックデータをメモリ上に構築
            using MemoryStream ms = new MemoryStream();
            using BinaryWriter trackWriter = new BinaryWriter(ms);

            long previousTick = 0;

            foreach (var ev in events.OrderBy(e => e.Tick))
            {
                if (ev.Data == null || ev.Data.Length == 0)
                    continue;

                long delta = ev.Tick - previousTick;

                if (delta < 0 || delta > 0x0FFFFFFF)
                    throw new InvalidOperationException(
                        $"Invalid delta time: {delta}");

                // デルタタイム
                Common.Common.WriteVLQ(trackWriter, (uint)delta);

                byte status = ev.Data[0];

                if (status == 0xF0 || status == 0xF7)
                {
                    // SysEx
                    trackWriter.Write(status);

                    // F0/F7以降のデータ長
                    Common.Common.WriteVLQ(
                        trackWriter,
                        (uint)(ev.Data.Length - 1));

                    trackWriter.Write(
                        ev.Data,
                        1,
                        ev.Data.Length - 1);
                }
                else if (status == 0xFF)
                {
                    // Meta Event
                    // Dataは既に FF xx len ... の形式
                    trackWriter.Write(ev.Data);
                }
                else
                {
                    // 通常のMIDIメッセージ
                    trackWriter.Write(ev.Data);
                }

                previousTick = ev.Tick;
            }

            // End of Track
            Common.Common.WriteVLQ(trackWriter, 0);
            trackWriter.Write(new byte[] { 0xFF, 0x2F, 0x00 });

            trackWriter.Flush();

            // MTrkチャンク
            writer.Write(Encoding.ASCII.GetBytes("MTrk"));

            Common.Common.WriteUInt32BE(writer, (uint)ms.Length);

            writer.Write(ms.ToArray());
        }

    }
}
