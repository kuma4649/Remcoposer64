using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.Core
{
    public class ExportRCP : Exporter
    {
        private string fileName;

        /// <summary>
        /// 0 : rcp
        /// 1 : g36
        /// </summary>
        private int fileType;

        private Setting setting;
        private MIDIProject currentProject;

        public ExportRCP(string fileName, int v, Setting setting, MIDIProject currentProject)
        {
            this.fileName = fileName;
            this.fileType = v;
            this.setting = setting;
            this.currentProject = currentProject;
        }

        public override bool Save()
        {
            try
            {
                using FileStream fs = new FileStream(
                    fileName,
                    FileMode.Create,
                    FileAccess.Write
                );

                using (bw = new BinaryWriter(fs))
                {
                    if (fileType == 0)
                        Header_RCP();
                    else
                        Header_G36();

                    Rythm(fileType);
                    UserEx(fileType);
                    TrackData(fileType);
                }

                return true;
            }
            catch (Exception ex)
            {
                Log.Write(LogLevel.Error, $"ExportRCP: {ex.Message}");
                return false;
            }
        }


        private BinaryWriter bw;
        private Encoding enc = Encoding.GetEncoding(932);

        /// <summary>
        /// 固定長文字列を書き出す
        /// </summary>
        private void WriteString(string text, int length)
        {
            byte[] buf = new byte[length];

            if (!string.IsNullOrEmpty(text))
            {
                byte[] src = enc.GetBytes(text);
                Array.Copy(src, buf, Math.Min(src.Length, length));
            }

            bw.Write(buf);
        }

        /// <summary>
        /// 指定バイト数のゼロを書き出す
        /// </summary>
        private void WriteDummy(int length)
        {
            bw.Write(new byte[length]);
        }

        private void Header_RCP()
        {
            var info = currentProject.Information;

            // ファイル識別子（32byte）
            WriteString("RCM-PC98V2.0(C)COME ON MUSIC\r\n", 32);

            // タイトル（64byte）
            WriteString(info.Title, 64);

            // メモ（12行 × 28byte）
            string[] lines = (info.Memo ?? "")
                .Replace("\r\n", "\n")
                .Replace("\r", "\n")
                .Split('\n');

            for (int i = 0; i < 12; i++)
            {
                WriteString(i < lines.Length ? lines[i] : "", 28);
            }

            // Dummy（16byte）0x40で埋める
            bw.Write(Enumerable.Repeat((byte)0x40, 16).ToArray());

            // TimeBase 下位
            bw.Write((byte)(info.TimeBase & 0xff));

            // Tempo
            bw.Write((byte)info.Tempo);

            // 拍子
            bw.Write((byte)info.BeatDen);
            bw.Write((byte)info.BeatNum);

            // Key
            bw.Write((byte)info.Key);

            // Play BIAS
            bw.Write((byte)info.PlayBIAS);

            // CM6ファイル名（12byte + 4byte）
            WriteString(info.ControlFileCM6, 12);
            WriteDummy(4);

            // GSDファイル名（12byte + 4byte）
            WriteString(info.ControlFileGSD, 12);
            WriteDummy(4);

            // トラック数
            int trackCount = currentProject.Track.Count <= 18 ? 18 : 36;
            bw.Write((byte)trackCount);

            // TimeBase 上位
            bw.Write((byte)((info.TimeBase >> 8) & 0xff));

            // TONENAME.TBなどの未使用領域
            // リズム定義開始位置まで埋める
            long remain = 0x206 - bw.BaseStream.Position;

            if (remain < 0)
                throw new InvalidOperationException("RCPヘッダーサイズが不正です。");

            WriteDummy((int)remain);

        }

        private void Header_G36()
        {
            var info = currentProject.Information;

            // ファイル識別子（32byte）
            WriteString("COME ON MUSIC RECOMPOSER RCP3.0", 32);

            // タイトル（64byte）
            WriteString(info.Title, 64);

            // Dummy（64byte）
            bw.Write(Enumerable.Repeat((byte)0x20, 64).ToArray()); // 本家は空白埋め

            // Memo（360byte）
            WriteString(info.Memo, 360);

            // トラック数
            int trackCount = currentProject.Track.Count <= 18 ? 18 : 36;
            bw.Write((byte)trackCount);

            // Dummy
            WriteDummy(1);

            // TimeBase（2byte、リトルエンディアン）
            bw.Write((ushort)info.TimeBase);

            // Tempo
            bw.Write((byte)info.Tempo);

            // Dummy
            WriteDummy(1);

            // 拍子
            bw.Write((byte)info.BeatDen);
            bw.Write((byte)info.BeatNum);

            // Key
            bw.Write((byte)info.Key);

            // Play BIAS
            bw.Write((byte)info.PlayBIAS);

            // Dummy
            WriteDummy(6);
            bw.Write(Enumerable.Repeat((byte)0x40, 16).ToArray()); // 本家は 0x40 埋め
            WriteDummy(112);

            // GSD
            WriteString(info.ControlFileGSD, 12);
            WriteDummy(4);

            // GSD2
            WriteString(info.ControlFileGSD2, 12);
            WriteDummy(4);

            // CM6
            WriteString(info.ControlFileCM6, 12);
            WriteDummy(4);

            // Dummy
            WriteDummy(80);


        }

        private void Rythm(int fileType)
        {
            int max = fileType == 0 ? 32 : 128;
            List<MIDIRythm> rtm = currentProject.Rythm;

            // Rythm情報の書き出し
            for (int i = 0; i < max; i++)
            {
                if (i >= rtm.Count)
                {
                    WriteDummy(14);
                    WriteDummy(2);
                    continue;
                }

                WriteString(rtm[i].Name, 14);
                bw.Write((byte)rtm[i].Key);
                bw.Write((byte)rtm[i].Gt);

            }
        }

        private void UserEx(int fileType)
        {
            int numLen = 24;
            int byLen = 25;
            if (fileType != 0)
            {
                numLen = 23;
                byLen = 26;
            }

            List<MIDIUserExclusive> usr = currentProject.UserExclusive;

            for (int i = 0; i < 8; i++)
            {
                MIDIUserExclusive ux = (usr != null && i < usr.Count) ? usr[i] : null;

                WriteString(ux?.Name, numLen);
                for (int j = 1; j < byLen; j++)
                {
                    if (ux?.Exclusive == null || j >= ux.Exclusive.Length)
                    {
                        bw.Write((byte)0xf7);
                        continue;
                    }

                    bw.Write(ux.Exclusive[j]);
                }
            }

        }

        private void TrackData(int fileType)
        {
            int trkLen = currentProject.Track.Count <= 18 ? 18 : 36;
            if (currentProject.Track.Count > 36)
                Log.Write(LogLevel.Warning, "ExportRCP: 37トラック目以降は書き出せません。");

            LinkedListNode<MIDITrack> trk = currentProject.Track.First;
            for (int i = 0; i < trkLen; i++)
            {
                MIDITrack t = trk?.Value;
                List<byte[]> lines = BuildEventLines(t);

                // トラックヘッダー（サイズ欄を除く）
                List<byte> body = new List<byte>();

                // トラックナンバー
                body.Add((byte)(t != null ? t.TrackNumber + 1 : i + 1));

                // リズムモード
                body.Add((byte)(t != null && t.RythmMode ? 0x80 : 0x00));

                // 出力デバイス・チャンネル
                if (t == null || (t.OutChannel == null && t.OutDevice == 0))
                {
                    body.Add((byte)255);
                }
                else
                {
                    int ch = (t.OutChannel == null ? 0 : (int)t.OutChannel) + (t.VstiId == null ? t.OutDevice : Math.Max(t.OutDevice, 0)) * 16;
                    body.Add((byte)ch);
                }

                // Key（未指定は0x80、負の値は+128）
                int key = 0x80;
                if (t != null && t.Key != null)
                {
                    int k = (int)t.Key;
                    key = k >= 0 ? k : k + 128;
                }
                body.Add((byte)key);

                // St
                body.Add((byte)((t?.St ?? 0) & 0xff));

                // Mute
                body.Add((byte)(t != null && t.Mute ? 1 : 0));

                // トラック名
                byte[] buf = new byte[36];
                if (!string.IsNullOrEmpty(t?.Name))
                {
                    byte[] src = enc.GetBytes(t.Name);
                    Array.Copy(src, buf, Math.Min(src.Length, 36));
                }
                body.AddRange(buf);

                foreach (byte[] line in lines)
                    body.AddRange(line);

                // サイズ欄を含む全体の長さ（リトルエンディアン。rcp:2byte / g36:4byte）
                if (fileType == 0)
                {
                    int size = body.Count + 2;
                    if (size > 0xffff)
                        throw new InvalidOperationException($"トラック{i + 1}が大きすぎてRCP形式では保存できません。G36形式を使ってください。");
                    bw.Write((ushort)size);
                }
                else
                {
                    bw.Write((uint)(body.Count + 4));
                }
                bw.Write(body.ToArray());

                trk = trk?.Next;
            }
        }

        /// <summary>
        /// 通常のイベント1行 (rcp: cmd,st,gt,vel / g36: cmd,vel,st(2),gt(2))
        /// </summary>
        private byte[] Line(int cmd, int st, int gt = 0, int vel = 0)
        {
            st = Limit(st, "ST");
            gt = Limit(gt, "GT");

            if (fileType == 0)
                return [(byte)cmd, (byte)st, (byte)gt, (byte)vel];

            return [(byte)cmd, (byte)vel, (byte)st, (byte)(st >> 8), (byte)gt, (byte)(gt >> 8)];
        }

        private int Limit(int value, string name)
        {
            int max = fileType == 0 ? 0xff : 0xffff;
            if (value >= 0 && value <= max) return value;

            Log.Write(LogLevel.Warning, $"ExportRCP: {name}={value} は範囲外のため丸めました。");
            return Math.Clamp(value, 0, max);
        }

        /// <summary>
        /// F7 で始まる継続行として data を追加する (rcp: 2byte/行, g36: 5byte/行)
        /// </summary>
        private void AddContinuation(List<byte[]> lines, byte[] data, int start, byte pad)
        {
            int perLine = fileType == 0 ? 2 : 5;
            int head = fileType == 0 ? 2 : 1;

            for (int pos = start; pos < data.Length; pos += perLine)
            {
                byte[] line = new byte[head + perLine];
                line[0] = 0xf7;
                for (int j = 0; j < perLine; j++)
                    line[head + j] = pos + j < data.Length ? data[pos + j] : pad;
                lines.Add(line);
            }
        }

        private void AddComment(List<byte[]> lines, string text)
        {
            List<byte> bytes = new List<byte>(enc.GetBytes(text ?? ""));
            int first = fileType == 0 ? 2 : 5;

            // 20byte を最低長とし、行の区切りまで空白で埋める
            while (bytes.Count < 20 || (bytes.Count - first) % first != 0)
                bytes.Add(0x20);

            byte[] data = bytes.ToArray();
            byte[] line = new byte[fileType == 0 ? 4 : 6];
            line[0] = 0xf6;
            Array.Copy(data, 0, line, line.Length - first, first);
            lines.Add(line);

            AddContinuation(lines, data, first, 0x20);
        }

        private readonly List<(int Index, MIDISameMeasEvent Same)> sameMeasList = new();

        private List<byte[]> BuildEventLines(MIDITrack t)
        {
            sameMeasList.Clear();
            List<byte[]> lines = new List<byte[]>();
            // 各小節の先頭行の番号（SameMeas の参照先）
            List<int> measStart = new List<int> { 0 };

            if (t != null)
            {
                foreach (MIDIPart part in t.Part)
                {
                    foreach (MIDIEvent ev in part.Event)
                    {
                        if (ev.Type == MIDIEventType.MetaEndOfTrack) continue;

                        AddEvent(lines, measStart, ev);
                    }
                }
            }

            // 全小節の位置が決まってから SameMeas を書く (後ろの小節を参照する場合がある)
            foreach (var (index, same) in sameMeasList)
                lines[index] = SameMeasLine(measStart, same);

            // 本家は全バイトを FE で埋める
            lines.Add(Line(0xfe, 0xfe, 0xfe, 0xfe));
            return lines;
        }

        private void AddEvent(List<byte[]> lines, List<int> measStart, MIDIEvent ev)
        {
            switch (ev)
            {
                case MIDINoteEvent n:
                    lines.Add(Line(n.KeyNumber, n.ST, n.GT, n.Vel));
                    break;

                case MIDIBarLineEvent:
                    // G36 は FD FD FD 00 FD 00、RCP は FD 00 00 00
                    lines.Add(fileType == 0 ? Line(0xfd, 0) : Line(0xfd, 0xfd, 0xfd, 0xfd));
                    measStart.Add(lines.Count);
                    break;

                case MIDISameMeasEvent same:
                    // 小節線なしで SameMeas が来たら、そこまでを1小節と数える (本家と同じ)
                    if (measStart[^1] != lines.Count)
                        measStart.Add(lines.Count);
                    sameMeasList.Add((lines.Count, same));
                    lines.Add([]); // 後で差し替える
                    measStart.Add(lines.Count);
                    break;

                case MIDIControlChangeEvent cc:
                    lines.Add(Line(0xeb, cc.ST, cc.ControllerNumber, cc.ControllerValue));
                    break;

                case MIDIProgramChangeEvent pc:
                    lines.Add(Line(0xec, pc.ST, pc.ProgramNumber));
                    break;

                case MIDIBankProgramLEvent bl: // Bank Prg の派生なので先に判定する
                    lines.Add(Line(0xe1, bl.ST, bl.ProgramNumber, bl.ControlChange));
                    break;

                case MIDIBankProgramEvent bp:
                    lines.Add(Line(0xe2, bp.ST, bp.ProgramNumber, bp.ControlChange));
                    break;

                case MIDIChannelPressureEvent cp:
                    lines.Add(Line(0xea, cp.ST, cp.PressureValue));
                    break;

                case MIDIPolyphonicKeyPressureEvent pp:
                    lines.Add(Line(0xed, pp.ST, pp.KeyNumber, pp.PressureValue));
                    break;

                case MIDIPitchBendEvent pb:
                    lines.Add(Line(0xee, pb.ST, pb.PitchValue & 0x7f, (pb.PitchValue >> 7) & 0x7f));
                    break;

                case MIDITempoEvent tm:
                    {
                        // 曲の基準テンポに対する比率 (64 = 等倍)
                        double baseTempo = currentProject.Information.Tempo;
                        int ratio = Math.Clamp((int)Math.Round(tm.TempoValue * 64.0 / baseTempo), 1, 255);
                        int slope = tm.RelativeTempoChange ? tm.RelativeTempoChangeValue : 0;
                        lines.Add(Line(0xe7, tm.ST, ratio, slope));
                        break;
                    }

                case MIDIRolandDeviceEvent rd:
                    lines.Add(Line(0xdf, rd.ST, rd.RolandDev_gt, rd.RolandDev_vel));
                    break;

                case MIDIRolandBaseEvent rb:
                    lines.Add(Line(0xdd, rb.ST, rb.RolandBase_gt, rb.RolandBase_vel));
                    break;

                case MIDIRolandParaEvent rp:
                    lines.Add(Line(0xde, rp.ST, rp.RolandPara_gt, rp.RolandPara_vel));
                    break;

                case MIDIYamahaDeviceEvent yd:
                    lines.Add(Line(0xd2, yd.ST, yd.YamahaDev_gt, yd.YamahaDev_vel));
                    break;

                case MIDIYamahaBaseEvent yb:
                    lines.Add(Line(0xd0, yb.ST, yb.YamahaBase_gt, yb.YamahaBase_vel));
                    break;

                case MIDIXGParaEvent xg: // Yam Para の派生なので先に判定する
                    lines.Add(Line(0xd3, xg.ST, xg.YamahaPara_gt, xg.YamahaPara_vel));
                    break;

                case MIDIYamahaParaEvent yp:
                    lines.Add(Line(0xd1, yp.ST, yp.YamahaPara_gt, yp.YamahaPara_vel));
                    break;

                case MIDIUsrExEvent ux:
                    {
                        // 番号は MIDIMessage に残っている (0x90～0x97)
                        int cmd = ux.MIDIMessage is { Length: > 0 } m && m[0] >= 0x90 && m[0] <= 0x97
                            ? m[0]
                            : (int)ux.Type & 0xff;
                        lines.Add(Line(cmd, ux.ST, ux.GT, ux.VEL));
                        break;
                    }

                case MIDISysExEvent sx:
                    {
                        // Ch Exclusive: 先頭行に ST,GT,VEL、本体(F0 を除く)は継続行
                        byte[] data = sx.Data ?? [];
                        int start = data.Length > 0 && data[0] == 0xf0 ? 1 : 0;
                        lines.Add(Line(0x98, sx.ST, sx.GT, sx.VEL));
                        AddContinuation(lines, data, start, 0xf7);
                        break;
                    }

                case MIDIExtCmdEvent ec:
                    // 先頭行に ST と種類、文字列は継続行 (詰め物は F7)
                    lines.Add(Line(0x99, ec.ST, ec.Kind));
                    AddContinuation(lines, enc.GetBytes(ec.Command ?? ""), 0, 0xf7);
                    break;

                case MIDIKeyScanEvent ks:
                    lines.Add(Line(0xe5, ks.ST, ks.KeyCode));
                    break;

                case MIDIKeyChangeEvent kc:
                    // RCP はキーの値を ST の位置に持つ。時間がある場合は休符で補う
                    lines.Add(Line(0xf5, kc.KeyValue));
                    if (kc.ST > 0)
                        lines.Add(Line(60, kc.ST));
                    break;

                case MIDIMidiChEvent mc:
                    lines.Add(Line(0xe6, mc.ST, mc.ChannelNumber));
                    break;

                case MIDILoopStartEvent:
                    // RCP の本家は F9 01 00 00 (G36 は実物が未確認なので 0 のまま)
                    lines.Add(fileType == 0 ? Line(0xf9, 1) : Line(0xf9, 0));
                    break;

                case MIDILoopEndEvent le:
                    lines.Add(Line(0xf8, le.LoopCounter));
                    break;

                case MIDIMemoEvent memo:
                    AddComment(lines, memo.Text);
                    break;

                case MIDIMarkerEvent marker:
                    AddComment(lines, marker.Text);
                    break;

                // DX7 などの読み込んだままのコマンド
                case MIDIMetaEvent meta
                    when meta.MIDIMessage is { Length: 1 } code && code[0] >= 0x80 && code[0] != 0xf5
                         && meta.MIDIMessageLst is { Length: > 0 } lst && lst[0] != null:
                    lines.Add(Line(code[0], meta.ST, lst[0][0], lst[0].Length > 1 ? lst[0][1] : 0));
                    break;

                default:
                    Log.Write(LogLevel.Warning, $"ExportRCP: 書き出せないイベントです。{ev.Type} ({ev.Meas + 1}:{ev.Step + 1})");
                    break;
            }
        }

        private byte[] SameMeasLine(List<int> measStart, MIDISameMeasEvent same)
        {
            int meas = same.RepeatMeas;
            int target = 0;

            if (meas >= 0 && meas < measStart.Count)
                target = measStart[meas];
            else
                Log.Write(LogLevel.Warning, $"ExportRCP: SameMeas の参照先が不正です。({meas + 1})");

            if (fileType == 0)
            {
                // 参照先のトラック先頭からのバイト位置
                int offset = 44 + 4 * target;
                return [0xfc, (byte)meas, (byte)((offset & 0xfc) | ((meas >> 8) & 0x03)), (byte)(offset >> 8)];
            }
            else
            {
                // (バイト位置 + 0xf2) / 6 = 48 + 行番号
                int offset = 48 + target;
                return [0xfc, 0, (byte)meas, (byte)(meas >> 8), (byte)offset, (byte)(offset >> 8)];
            }
        }

    }
}
