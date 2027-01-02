using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using System.Text;

namespace Remcoposer64.Core
{
    public class ImportRcp
    {
        //ファイル名保存用
        private string fn = "";

        //設定参照用
        private Setting setting = null;
        private byte[] bs = null;
        private int ptr = 0;
        private MIDIProject prj;
        private List<MIDIRythm> rtm;
        private MIDITrack[] trk;
        private MIDIPart[] prt;


        private bool IsG36 = false;
        private int trkLen = 0;
        private int rcpVer = 0;
        private Encoding enc;

        //private int trkTick = 0;
        //private int meaTick = 0;
        //private int meaInd = 0;
        private bool endTrack = false;
        private Dictionary<byte, byte> taiDic;
        private int stDevNum = 0;
        private int pt = 0;
        private int skipPtr = 4;

        private List<byte> mojiHantei;
        private List<byte[]> trackNameAry;

        //コンストラクタ
        public ImportRcp(string fn, Setting setting)
        {
            this.fn = fn;
            this.setting = setting;
        }

        public MIDIProject Load()
        {
            mojiHantei = new List<byte>();
            trackNameAry = new List<byte[]>();
            
            prj = new MIDIProject(setting);
            bs = null;
            prj.Information.FileFullName = fn;
            prj.Information.FileName = Path.GetFileNameWithoutExtension(fn);
            prj.Information.MaxLengthMIDIOut = 0;

            #region ファイル読込（オンメモリバッファ）

            using (FileStream fs = new FileStream(fn, FileMode.Open, FileAccess.Read))
            {
                bs = new byte[fs.Length];
                fs.ReadExactly(bs);
                fs.Close();
            }

            #endregion

            int retryCount = 2;
            while (retryCount > 0)
            {
                try
                {

                    if (retryCount != 1) Header();
                    else Header(true);

                    Rythm();
                    UserEx();
                    TrackData();

                    break;
                }
                catch (IndexOutOfRangeException )
                {
                    prj.Track.Clear();
                    prj.Rythm.Clear();
                    prj.UserExclusive.Clear();
                    ptr = 0;
                    retryCount--;
                }
            }

            LinkedListNode<MIDITrack> nTrk = prj.Track.Last;
            while (nTrk!=null)
            {
                if (nTrk.Value.Part.First.Value.Event.Count < 1)
                {
                    prj.Track.RemoveLast();
                    nTrk = prj.Track.Last;
                }
                else
                    break;
            }

            enc = IsG36 ? Encoding.GetEncoding(932)
                : Common.Common.GetCode(mojiHantei.ToArray()) ?? Encoding.UTF8;
            nTrk = prj.Track.First;
            int i = 0;
            while (nTrk != null)
            {
                if (trackNameAry.Count != i)
                {
                    nTrk.Value.Name =
                        enc.GetString(trackNameAry[i++]).Replace("\0", "");
                }
                nTrk = nTrk.Next;
            }

            ComputeLength();

            return prj;
        }

        /// <summary>
        /// 文字列の文字コード。G36 は Shift-JIS 固定、RCP は内容から判定する
        /// </summary>
        private Encoding TextEncoding(byte[] data, int index, int length)
        {
            if (IsG36) return Encoding.GetEncoding(932);
            return Common.Common.GetCode(data, index, length) ?? Encoding.UTF8;
        }

        private void Header(bool force = false)
        {
            string str = "";

            enc = Common.Common.GetCode(bs, ptr, 32);
            if (enc == null) enc = Encoding.UTF8;
            str = enc.GetString(bs, ptr, 32);
            if (str != "RCM-PC98V2.0(C)COME ON MUSIC\r\n\0\0")
            {
                if (str != "COME ON MUSIC RECOMPOSER RCP3.0\0")
                {
                    throw new Exception("RCPファイルではないようです");
                }
                else
                {
                    IsG36 = true;
                }
            }
            ptr += 32;

            //タイトル
            enc = TextEncoding(bs, ptr, 64);
            str = (enc.GetString(bs, ptr, 64)).Replace("\0", "");
            ptr += 64;
            prj.Information.Title = str;

            if (IsG36)
            {
                Header_G36();
            }
            else
            {
                Header_RCP(force);
            }
        }

        private void Header_G36()
        {
            string str = "";

            // dummy skip
            ptr += 64;

            // Memo (360byte)
            enc = TextEncoding(bs, ptr, 360);
            str = (enc.GetString(bs, ptr, 360)).Replace("\0", "");
            prj.Information.Memo = str;
            ptr += 360;

            // トラック数
            trkLen = bs[ptr++];
            if (trkLen != 18 && trkLen != 36) trkLen = 18;

            // dummy skip
            ptr++;

            // Timebase
            prj.Information.TimeBase = bs[ptr] + (bs[ptr + 1] * 0x100);
            ptr += 2;

            // Tempo
            prj.Information.Tempo = bs[ptr++];
            if (prj.Information.Tempo < 8 || prj.Information.Tempo > 250)
            {
                prj.Information.Tempo = 120;
            }

            // dummy skip
            ptr++;

            // 拍子
            prj.Information.BeatDen = bs[ptr++];
            prj.Information.BeatNum = bs[ptr++];

            // Key
            prj.Information.Key = bs[ptr++];

            // Play BIAS
            prj.Information.PlayBIAS = bs[ptr++];

            // dummy skip
            ptr += 6;
            ptr += 16;
            ptr += 112;

            // .GSD
            enc = TextEncoding(bs, ptr, 12);
            prj.Information.ControlFileGSD =
                enc.GetString(bs, ptr, 12).Replace("\0", "");
            ptr += 12;
            ptr += 4;

            // .GSD2
            enc = TextEncoding(bs, ptr, 12);
            prj.Information.ControlFileGSD2 =
                enc.GetString(bs, ptr, 12).Replace("\0", "");
            ptr += 12;
            ptr += 4;

            // .CM6
            enc = TextEncoding(bs, ptr, 12);
            prj.Information.ControlFileCM6 =
                enc.GetString(bs, ptr, 12).Replace("\0", "");
            ptr += 12;
            ptr += 4;

            // dummy skip
            ptr += 80;
        }

        private void Header_RCP(bool force)
        {
            string str = "";

            // Memo (12行 × 28byte)
            str = "";
            for (int i = 0; i < 12; i++)
            {
                str += enc
                    .GetString(bs, ptr + i * 28, 28)
                    .Replace("\0", "") + "\r\n";
            }
            ptr += 336;
            prj.Information.Memo = str;

            // dummy skip
            ptr += 16;

            // Timebase 下位
            prj.Information.TimeBase = bs[ptr++];

            // Tempo
            prj.Information.Tempo = bs[ptr++];

            // 拍子
            prj.Information.BeatDen = bs[ptr++];
            prj.Information.BeatNum = bs[ptr++];

            // Key
            prj.Information.Key = bs[ptr++];

            // Play BIAS
            prj.Information.PlayBIAS = bs[ptr++];

            // .CM6
            enc = TextEncoding(bs, ptr, 12);
            prj.Information.ControlFileCM6 =
                enc.GetString(bs, ptr, 12).Replace("\0", "");
            ptr += 12;
            ptr += 4;

            // .GSD
            enc = TextEncoding(bs, ptr, 12);
            prj.Information.ControlFileGSD =
                enc.GetString(bs, ptr, 12).Replace("\0", "");
            ptr += 12;
            ptr += 4;

            // トラック数
            trkLen = bs[ptr++];
            switch (trkLen)
            {
                case 0:
                    if (!force) trkLen = 36;
                    else trkLen = 18;
                    rcpVer = 0;
                    break;
                case 18:
                    rcpVer = 1;
                    break;
                case 36:
                    rcpVer = 2;
                    break;
            }

            // Timebase 上位
            prj.Information.TimeBase += bs[ptr++] * 0x100;

            // TONENAME.TB? 無視

            // リズム定義部まで移動
            ptr = 0x206;
        }

        private void Rythm()
        {
            rtm = new List<MIDIRythm>();
            int n = IsG36 ? 128 : 32;

            for (int i = 0; i < n; i++)
            {
                MIDIRythm r = new MIDIRythm();
                enc = TextEncoding(bs, ptr, 14);
                r.Name = enc.GetString(bs, ptr, 14).Replace("\0", "");
                ptr += 14;
                r.Key = bs[ptr++];
                r.Gt = bs[ptr++];
                rtm.Add(r);
            }

            prj.Rythm = rtm;
        }

        private void UserEx()
        {
            prj.UserExclusive = new List<MIDIUserExclusive>();

            int numLen = 24;
            int byLen = 25;
            if (IsG36)
            {
                numLen = 23;
                byLen = 26;
            }

            for (int i = 0; i < 8; i++)
            {
                MIDIUserExclusive ux = new MIDIUserExclusive();
                enc = TextEncoding(bs, ptr, numLen);
                ux.Name = enc.GetString(bs, ptr, numLen).Replace("\0", "");
                ux.Memo = ux.Name;
                ptr += numLen;

                ux.Exclusive = new byte[byLen];
                ux.Exclusive[0] = 0xF0;

                for (int j = 1; j < byLen; j++)
                {
                    ux.Exclusive[j] = bs[ptr++];
                }

                prj.UserExclusive.Add(ux);
            }

        }

        private void TrackData()
        {
            initTrkPrt(); //トラックと小節を準備する

            for (int i = 0; i < trkLen; i++)
            {
                if (ptr >= bs.Length) 
                    continue;

                int bsptr = ptr;
                int trkSize = bs[ptr++] * 0x100 + bs[ptr++];

                //Size dummy(?) skip
                if (IsG36) ptr += 2;

                int trkNumber = 0;

                if (IsG36)
                {
                    trkNumber = i;
                    ptr++;
                }
                else
                {
                    trkNumber = bs[ptr++] - 1;
                    if (trkNumber < 0)
                        trkNumber = i;
                }

                // リズムモード
                trk[trkNumber].RythmMode = (bs[ptr++] == 0x80);

                // 出力デバイス・チャンネル
                int ch = bs[ptr++];

                if (ch != 255)
                {
                    int n=0;
                    if (setting.midiOut != null
                        && setting.midiOut.lstMidiOutInfo != null
                        && setting.midiOut.lstMidiOutInfo.Count > 0
                        && setting.midiOut.lstMidiOutInfo.Count > setting.midiOut.CurrentDev
                        && setting.midiOut.lstMidiOutInfo[setting.midiOut.CurrentDev] != null
                        )
                        n = (stDevNum + (ch / 16)) % setting.midiOut.lstMidiOutInfo[setting.midiOut.CurrentDev].Length;

                    trk[trkNumber].OutDevice = n;
                    trk[trkNumber].OutChannel = ch % 16;
                    if (n + 1 > prj.Information.MaxLengthMIDIOut) prj.Information.MaxLengthMIDIOut = n + 1;
                }
                else
                {
                    trk[trkNumber].OutDevice = 0;
                    trk[trkNumber].OutChannel = null;
                    if (1 > prj.Information.MaxLengthMIDIOut) prj.Information.MaxLengthMIDIOut = 1;
                }

                // 入力デバイスは常に None
                trk[trkNumber].InDevice = 0;
                trk[trkNumber].InChannel = null;

                // Key
                trk[trkNumber].Key = bs[ptr++];
                if ((trk[trkNumber].Key & 0x80) == 0x80)
                {
                    trk[trkNumber].Key = null;
                }
                else
                {
                    trk[trkNumber].Key =
                        (trk[trkNumber].Key > 63)
                        ? trk[trkNumber].Key - 128
                        : trk[trkNumber].Key;
                }

                // St
                trk[trkNumber].St = bs[ptr++];
                if (rcpVer > 0)
                {
                    trk[trkNumber].St =
                        (trk[trkNumber].St > 127)
                        ? trk[trkNumber].St - 256
                        : trk[trkNumber].St;
                }

                // Mute
                trk[trkNumber].Mute = (bs[ptr++] == 1);

                // トラック名

                byte[] dmy = new byte[36];
                Array.Copy(bs, ptr, dmy, 0, 36);
                mojiHantei.AddRange(dmy);
                trackNameAry.Add(dmy);

                //enc = Common.Common.GetCode(bs, ptr, 36);
                //if (enc == null) enc = Encoding.UTF8;
                //trk[trkNumber].Name =
                //    enc.GetString(bs, ptr, 36).Replace("\0", "");
                ptr += 36;

                // イベント読み込み準備
                //trkTick = 0;
                taiDic = new Dictionary<byte, byte>();
                //meaTick = 0;
                //meaInd = 0;

                // イベント読み込み
                musData(trk[trkNumber], bs);

                // SameMeasure のリンク
                extractSame(trk[trkNumber]);
            }
        }

        private void initTrkPrt()
        {
            trk = new MIDITrack[trkLen];
            prt = new MIDIPart[trkLen];

            for (int i = 0; i < trkLen; i++)
            {
                // トラック作成
                trk[i] = new MIDITrack();

                // プロジェクトへ登録
                prj.insertTrack(i, trk[i]);   // ← Remcoposer64 にこのメソッドがある前提

                trk[i].Number = i;
                // パート初期化
                trk[i].clearAllPartMemory();  // ← Remcoposer64 に存在するならそのまま

                prt[i] = new MIDIPart();
                prt[i].Name = $"Track {i + 1} Part";

                // トラックにパートを追加
                trk[i].insertPart(0, prt[i]);
            }
        }

        private void musData(MIDITrack trkn, byte[] ebs)
        {
            endTrack = false;
            pt = ptr;

            LinkedListNode<MIDIPart> prt = trkn.Part.First;

            while (!endTrack)
            {
                LinkedListNode<MIDIEvent> pEvt = prt.Value.Event.Last;
                int[] pk = null;

                if (!IsG36)
                {
                    pk = new int[4] { ebs[pt], ebs[pt + 1], ebs[pt + 2], ebs[pt + 3] };
                }
                else
                {
                    pk = new int[4] { ebs[pt], ebs[pt + 2] + ebs[pt + 3] * 0x100, ebs[pt + 4] + ebs[pt + 5] * 0x100, ebs[pt + 1] };
                    skipPtr = 6;
                }

                if (pk[0] < 0x80)
                {
                    onpu(trkn, pk, pEvt);
                }
                else
                {
                    command(trkn, pk, ebs, pEvt);
                }
            }

            ptr = pt;
        }

        /// <summary>
        /// セームメジャー　イベントの割だし
        /// </summary>
        private void extractSame(MIDITrack trk)
        {
            // Part は 1 つだけ
            var part = trk.Part.First;

            LinkedListNode<MIDIEvent> nevt = part.Value.Event.First;

            while (nevt != null)
            {
                MIDIEvent evt = nevt.Value;

                // SameMeasure 判定
                if (evt.Type != MIDIEventType.SameMeas)
                {
                    nevt = nevt.Next;
                    continue;
                }

                MIDISameMeasEvent sevt = (MIDISameMeasEvent)evt;

                // --- オフセット計算 ---
                // 通常 RCP
                int ofsMea = sevt.MIDIMessage[0] + (sevt.MIDIMessage[1] & 3) * 0x100;
                // G36 は 3バイト構造
                if (IsG36) ofsMea = sevt.MIDIMessage[0] + sevt.MIDIMessage[2] * 0x100;

                int Mea = 0;
                int MeaS = 0;

                LinkedListNode<MIDIEvent> nmEvt = part.Value.Event.First;
                MIDIEvent mEvt = nmEvt.Value;

                // --- オフセットが 0 の場合はリンク不要 ---
                if (ofsMea == 0)
                {
                    // --- リンク設定 ---
                    if (mEvt != null) sevt.RepeatMeas = Mea;
                    nevt = nevt.Next;
                    continue;
                }

                while (mEvt != null)
                {
                    MeaS = 0;

                    LinkedListNode<MIDIEvent> nnEvt = nmEvt.Next;
                    MIDIEvent nEvt = nnEvt?.Value;
                    int s = 1;

                    // 次が SameMeasure なら小節進めない
                    if (nEvt != null && nEvt.Type == MIDIEventType.SameMeas)
                        s = 0;
                    
                    if (mEvt.Type == MIDIEventType.BarLine) MeaS = s;// MeasureEnd の場合
                    else if (mEvt.Type == MIDIEventType.SameMeas)// SameMeasure の場合
                    {
                        Mea++;
                        if (ofsMea == Mea) break;
                        MeaS = s;
                    }

                    nmEvt = nmEvt.Next;
                    mEvt = nmEvt?.Value;
                    Mea += MeaS;

                    if (ofsMea == Mea) break;
                }

                // --- リンク設定 ---
                if (mEvt != null) sevt.RepeatMeas = Mea;
                nevt = nevt.Next;
            }

//#if DEBUG
//            Debug.WriteLine($"Part Name: {part.Value.Name} ");
//            nevt = part.Value.Event.First;
//            while(nevt != null)
//            {
//                MIDIEvent evt = nevt.Value;
//                // SameMeasure 判定
//                if (evt.Type != MIDIEventType.SameMeas)
//                {
//                    nevt = nevt.Next;
//                    continue;
//                }
//                MIDISameMeasEvent sevt = (MIDISameMeasEvent)evt;
//                Debug.WriteLine($"SameMeasure: {sevt.ST} / RepeatMeas: {sevt.RepeatMeas}");
//                nevt = nevt.Next;
//            }
//#endif
        }

        private void onpu(MIDITrack trkn, int[] pk, LinkedListNode<MIDIEvent> pEvt)
        {
            // pk[0] = Note
            // pk[1] = Step
            // pk[2] = Gate
            // pk[3] = Velocity

            // Note ON メッセージ
            byte[] msg = new byte[3]
            {
                0x90,           // NoteOn
                (byte)pk[0],    // Note number
                (byte)pk[3]     // Velocity
            };

            // イベント挿入
            ImportHelper.insertEventNode(
                trkn.Part.First.Value,
                pEvt,
                pk[1],              // Step
                MIDIEventType.NoteON,
                msg,
                pk[2]               // GateTime
            );

            // 次のイベントへ進める
            pt += skipPtr;
        }

        private void command(MIDITrack trkn, int[] pk, byte[] ebs, LinkedListNode<MIDIEvent> pEvt)
        {
            List<byte> ex = null;

            switch (pk[0])
            {
                case 0x98: // CH Exclusive
                    pt += skipPtr;
                    ex = new List<byte>();
                    ex.Add(0xF0);

                    while (ebs[pt] == 0xf7)
                    {
                        if (IsG36)
                        {
                            pt++;
                            ex.Add(ebs[pt++]);
                            ex.Add(ebs[pt++]);
                            ex.Add(ebs[pt++]);
                            ex.Add(ebs[pt++]);
                            ex.Add(ebs[pt++]);
                        }
                        else
                        {
                            pt += 2;
                            ex.Add(ebs[pt++]);
                            ex.Add(ebs[pt++]);
                        }
                    }

                    ex.Add((byte)(pk[2] & 0xff));
                    ex.Add((byte)(pk[3] & 0xff));

                    ImportHelper.insertSpEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDISpEventType.ChExclusive,
                        new byte[1][] { ex.ToArray() }
                    );
                    break;

                case 0x90: // User Exclusive 1
                case 0x91:
                case 0x92:
                case 0x93:
                case 0x94:
                case 0x95:
                case 0x96:
                case 0x97:
                case 0xc0: // DX7 Function
                case 0xc1:
                case 0xc2:
                case 0xc3:
                case 0xc5:
                case 0xc6:
                case 0xc7:
                case 0xc8:
                case 0xc9:
                case 0xca:
                case 0xcb:
                case 0xcc:
                case 0xcd:
                case 0xce:
                case 0xcf:
                case 0xdc:
                case 0xd0: // Yam Base
                case 0xd1: // Yam Para
                case 0xd2: // Yam Dev#
                case 0xd3:
                case 0xdd: // Rol Base
                case 0xde: // Rol Para
                case 0xdf: // Rol Dev#
                    ImportHelper.insertSpEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        (MIDISpEventType)pk[0],
                        new byte[1][] { new byte[2] { (byte)pk[2], (byte)pk[3] } }
                    );
                    pt += skipPtr;
                    break;

                case 0xe1: // Bank & Program (LSB)
                    ImportHelper.insertSpEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDISpEventType.BankProgramL,
                        new byte[2][] {
                    new byte[2]{ (byte)MIDIEventType.ProgramChange, (byte)pk[2] },
                    new byte[3]{ (byte)MIDIEventType.ControlChange, 0x20, (byte)pk[3] }
                        }
                    );
                    pt += skipPtr;
                    break;

                case 0xe2: // Bank & Program
                    ImportHelper.insertSpEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDISpEventType.BankProgram,
                        new byte[2][] {
                    new byte[2]{ (byte)MIDIEventType.ProgramChange, (byte)pk[2] },
                    new byte[3]{ (byte)MIDIEventType.ControlChange, 0x00, (byte)pk[3] }
                        }
                    );
                    pt += skipPtr;
                    break;

                case 0x99: // External Command
                    {
                        int extSt = pk[1];
                        int extKind = pk[2];
                        pt += skipPtr;

                        // 文字列は F7 の継続行にある (rcp: 2byte/行, g36: 5byte/行)
                        var extText = new List<byte>();
                        while (ebs[pt] == 0xf7)
                        {
                            for (int i = pt + (IsG36 ? 1 : 2); i < pt + skipPtr; i++)
                                extText.Add(ebs[i]);
                            pt += skipPtr;
                        }
                        // 末尾の詰め物を除く
                        while (extText.Count > 0 && extText[^1] is 0xf7 or 0x20 or 0x00)
                            extText.RemoveAt(extText.Count - 1);

                        ImportHelper.insertSpEventNode(
                            trkn.Part.First.Value,
                            pEvt,
                            extSt,
                            MIDISpEventType.OutSideProc,
                            new byte[2][] { new byte[1] { (byte)extKind }, extText.ToArray() }
                        );
                    }
                    break;

                case 0xe5: // KeyScan
                    ImportHelper.insertSpEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDISpEventType.KeyScan,
                        new byte[1][] { new byte[1] { (byte)pk[2] } }
                    );
                    pt += skipPtr;
                    break;

                case 0xe6: // MIDI CH
                    ImportHelper.insertSpEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDISpEventType.MIDICh,
                        new byte[1][] { new byte[2] { (byte)pk[2], (byte)pk[3] } }
                    );
                    pt += skipPtr;
                    break;

                case 0xe7: // TempoChange
                    LinkedListNode<MIDIEvent> nEvt= ImportHelper.insertSpEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDISpEventType.TempoChange,
                        new byte[1][] { new byte[2] { (byte)pk[2], (byte)pk[3] } }
                    );
                    MIDITempoEvent eve = (MIDITempoEvent)nEvt.Value;

                    double mul = eve.MIDIMessageLst[0][0] / 64.0;
                    if (eve.MIDIMessageLst[0][1] == 0)
                    {
                        int Tempo = (int)((double)prj.Information.Tempo * mul);
                        if (Tempo < 10) Tempo = 10;
                        else if (Tempo > 240) Tempo = 240;

                        eve.TempoValue = Tempo;
                    }
                    else
                    {
                        int Tempo = (int)((double)prj.Information.Tempo * mul);
                        eve.TempoValue = Tempo;
                        eve.RelativeTempoChange = true;
                        eve.RelativeTempoChangeValue = eve.MIDIMessageLst[0][1];
                    }

                    pt += skipPtr;
                    break;

                case 0xea: // Channel AfterTouch
                    ImportHelper.insertEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDIEventType.ChannelAfterTouch,
                        new byte[2] { (byte)MIDIEventType.ChannelAfterTouch, (byte)pk[2] },
                        0
                    );
                    pt += skipPtr;
                    break;

                case 0xeb: // ControlChange
                    ImportHelper.insertEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDIEventType.ControlChange,
                        new byte[3] { (byte)MIDIEventType.ControlChange, (byte)pk[2], (byte)pk[3] },
                        0
                    );
                    pt += skipPtr;
                    break;

                case 0xec: // Program Change
                    ImportHelper.insertEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDIEventType.ProgramChange,
                        new byte[2] { (byte)MIDIEventType.ProgramChange, (byte)pk[2] },
                        0
                    );
                    pt += skipPtr;
                    break;

                case 0xed: // Key AfterTouch
                    ImportHelper.insertEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDIEventType.KeyAfterTouch,
                        new byte[3] { (byte)MIDIEventType.KeyAfterTouch, (byte)pk[2], (byte)pk[3] },
                        0
                    );
                    pt += skipPtr;
                    break;

                case 0xee: // Pitch Bend
                    ImportHelper.insertEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        pk[1],
                        MIDIEventType.PitchBend,
                        new byte[3] { (byte)MIDIEventType.PitchBend, (byte)pk[2], (byte)pk[3] },
                        0
                    );
                    pt += skipPtr;
                    break;

                case 0xf5: // Key Change
                    ImportHelper.insertSpEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        0,
                        MIDISpEventType.KeyChange,
                        new byte[1][] { new byte[1] { (byte)pk[1] } } // キーの値は ST の位置
                    );
                    pt += skipPtr;
                    break;

                case 0xf6: // Comment
                    pt += skipPtr;
                    ex = new List<byte>();

                    if (IsG36)
                    {
                        ex.Add((byte)(pk[3] & 0xff));
                        ex.Add((byte)(pk[1] & 0xff));
                        ex.Add((byte)(pk[1] / 0x100));
                        ex.Add((byte)(pk[2] & 0xff));
                        ex.Add((byte)(pk[2] / 0x100));

                        while (ebs[pt] == 0xf7)
                        {
                            pt++;
                            ex.Add(ebs[pt++]);
                            ex.Add(ebs[pt++]);
                            ex.Add(ebs[pt++]);
                            ex.Add(ebs[pt++]);
                            ex.Add(ebs[pt++]);
                        }
                        // メッセージ確認
                        List<byte> exx = new List<byte>();
                        for (int i = 0; i < ex.Count; i++)
                        {
                            if (ex[i] == 0x00 && i + 1 < ex.Count && ex[i + 1] == 0x00)
                            {
                                break;
                            }
                            exx.Add(ex[i]);
                        }

                        ImportHelper.insertEventNode(
                            trkn.Part.First.Value,
                            pEvt,
                            0,
                            MIDIEventType.Memo,
                            exx.ToArray()
                        );
                    }
                    else
                    {
                        ex.Add((byte)pk[2]);
                        ex.Add((byte)pk[3]);

                        while (ebs[pt] == 0xf7)
                        {
                            pt += 2;
                            ex.Add(ebs[pt++]);
                            ex.Add(ebs[pt++]);
                        }

                        ImportHelper.insertEventNode(
                            trkn.Part.First.Value,
                            pEvt,
                            pk[1],
                            MIDIEventType.Memo,
                            ex.ToArray() 
                        );
                    }
                    break;

                case 0xf8: // Loop End
                    if (IsG36)
                    {
                        ImportHelper.insertSpEventNode(
                            trkn.Part.First.Value,
                            pEvt,
                            0,
                            MIDISpEventType.LoopEnd,
                            new byte[1][] {
                                [(byte)pk[1] , (byte)(pk[1] >> 8) ]
                            }
                        );
                    }
                    else
                    {
                        ImportHelper.insertSpEventNode(
                            trkn.Part.First.Value,
                            pEvt,
                            0,
                            MIDISpEventType.LoopEnd,
                            new byte[1][] {
                                [ (byte)pk[1] , 0 ]
                            }
                        );
                    }
                    pt += skipPtr;
                    break;

                case 0xf9: // Loop Start
                    ImportHelper.insertSpEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        0,
                        MIDISpEventType.LoopStart,
                        new byte[1][] {
                         null
                        }
                    );
                    pt += skipPtr;
                    break;

                case 0xFC: // Same Measure
                    if (IsG36)
                    {
                        ImportHelper.insertEventNode(
                            trkn.Part.First.Value,
                            pEvt,
                            0,
                            MIDIEventType.SameMeas,
                            new byte[3] {
                                (byte)pk[1],
                                (byte)(pk[3] & 0xff),
                                (byte)(pk[3] / 0x100)
                            }
                        );
                    }
                    else
                    {
                        ImportHelper.insertEventNode(
                            trkn.Part.First.Value,
                            pEvt,
                            0,
                            MIDIEventType.SameMeas,
                            new byte[3] {
                                (byte)pk[1],
                                (byte)pk[2],
                                (byte)pk[3]
                            }
                        );
                    }
                    pt += skipPtr;
                    break;

                case 0xFD: // Measure End
                    ImportHelper.insertEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        0,
                        MIDIEventType.BarLine,
                        null
                    );
                    pt += skipPtr;
                    break;

                case 0xFE: // End of Track
                    ImportHelper.insertEventNode(
                        trkn.Part.First.Value,
                        pEvt,
                        0,
                        MIDIEventType.MetaEndOfTrack,
                        null
                    );
                    pt += skipPtr;
                    endTrack = true;
                    break;

                default:
                    pt += skipPtr;
                    break;
            }
        }

        private Stack<(LinkedListNode<MIDIEvent>, int?)> LoopStack = new Stack<(LinkedListNode<MIDIEvent>, int?)>();
        private Stack<LinkedListNode<MIDIEvent>> SameMeasStack = new Stack<LinkedListNode<MIDIEvent>>();
        private Dictionary<(int track, int part, int meas), LinkedListNode<MIDIEvent>> measureStartNode = new();

        private void ComputeLength()
        {
            LinkedListNode<MIDITrack> nTrk = prj.Track.First;
            while (nTrk != null)
            {
                LinkedListNode<MIDIPart> nPrt = nTrk.Value.Part.First;
                while (nPrt != null)
                {
                    nPrt.Value.LengthTick = 0;
                    
                    LoopStack.Clear();
                    SameMeasStack.Clear();
                    measureStartNode.Clear();
                    Remcoposer64.ProjectData.Common.BuildMeasureStartNode(measureStartNode, nPrt.Value, 0, 0);

//#if DEBUG
//                    Debug.WriteLine($"{nPrt.Value.Name} -----------------------------------");
//                    foreach (var kvp in measureStartNode)
//                    {
//                        if (kvp.Value.Value.Type == MIDIEventType.SameMeas)
//                            Debug.WriteLine($"Track: {kvp.Key.track}, Part: {kvp.Key.part}, Measure: {kvp.Key.meas}, Node Type: {kvp.Value.Value.Type}, bytes:{string.Join(',', kvp.Value.Value.MIDIMessage)}");
//                        else
//                            Debug.WriteLine($"Track: {kvp.Key.track}, Part: {kvp.Key.part}, Measure: {kvp.Key.meas}, Node Type: {kvp.Value.Value.Type}");
//                    }
//                    foreach (var nevt in nPrt.Value.Event)
//                    {
//                        if (nevt.Type == MIDIEventType.SameMeas)
//                        {
//                            MIDISameMeasEvent sevt = (MIDISameMeasEvent)nevt;
//                            Debug.WriteLine($"SameMeasure Event: ST: {sevt.ST}, RepeatMeas: {sevt.RepeatMeas}, bytes:{string.Join(',', sevt.MIDIMessage)}");
//                        }
//                        else
//                        {
//                            Debug.WriteLine($"Event Type: {nevt.Type}, ST: {nevt.ST}");
//                        }
//                    }
//#endif

                    LinkedListNode<MIDIEvent> nEvt = nPrt.Value.Event.First;
                    while(nEvt!=null)
                    {
                        ComputeTick(nPrt, ref nEvt);
                    }

                    nPrt = nPrt.Next;
                }

                nTrk = nTrk.Next;
            }

        }

        private void ComputeTick(LinkedListNode<MIDIPart> nPrt, ref LinkedListNode<MIDIEvent> nEvt)
        {

            switch (nEvt.Value.Type)
            {
                case MIDIEventType.NoteON:

                    MIDINoteEvent ne = (MIDINoteEvent)nEvt.Value;
                    nPrt.Value.LengthTick += nEvt.Value.ST;
                    nEvt = nEvt.Next;
                    return;

                case MIDIEventType.LoopStart:
                    LoopStack.Push((nEvt.Next, null));
                    nEvt = nEvt.Next;
                    return;

                case MIDIEventType.LoopEnd:
                    if (LoopStack.Count > 0)
                    {
                        var (levt, lcnt) = LoopStack.Pop();
                        MIDILoopEndEvent leEvt = (MIDILoopEndEvent)nEvt.Value;
                        if (lcnt == null)
                        {
                            lcnt = leEvt.LoopCounter;
                        }

                        lcnt--;

                        if (lcnt > 0)
                        {
                            LoopStack.Push((levt, lcnt));
                            nEvt = levt;
                            return;
                        }
                    }
                    nEvt = nEvt.Next;
                    return;

                case MIDIEventType.SameMeas:
                    if (SameMeasStack.Count > 0)
                    {
                        nEvt = SameMeasStack.Pop();
                        return;
                    }

                    bool first = true;
                    while (nEvt.Value.Type == MIDIEventType.SameMeas)
                    {
                        var sevt = (MIDISameMeasEvent)nEvt.Value;
                        int target = sevt.RepeatMeas;

                        var key = (0, 0, target);

                        if (!measureStartNode.TryGetValue(key, out var jumpNode))
                        {
                            Log.Write(LogLevel.Error, $"ImportRcp.cs: same measureEvent: The link cannot be found : Part Name:{nPrt.Value.Name}");
                            goto jumpLabel;
                            //break;
                        }

                        if (jumpNode.Value.Type == MIDIEventType.BarLine)
                        {
                            nEvt = nEvt.Next;
                            return;
                            //if (jumpNode.Next.Value.Type == MIDIEventType.SameMeas)
                            //{
                            //    if (first) SameMeasStack.Push(nEvt.Next);
                            //    first = false;

                            //    if (nEvt == jumpNode.Next)
                            //    {
                            //        Log.Write(LogLevel.Error, $"ImportRcp.cs: same measureEvent: Self-reference Case 1 : Part Name:{nPrt.Value.Name} Event:{((MIDISameMeasEvent)nEvt.Value).RepeatMeas}");
                            //        nEvt = nEvt.Next;
                            //        break;
                            //    }

                            //    nEvt = jumpNode.Next;
                            //    continue;
                            //}

                            //// ★ 戻り位置をスタックに積む（元の位置の次イベント）
                            //if (first) SameMeasStack.Push(nEvt.Next);
                            //nEvt = jumpNode.Next;
                            //break;
                        }

                        if (jumpNode.Value.Type == MIDIEventType.SameMeas)
                        {
                            if (first) SameMeasStack.Push(nEvt.Next);
                            first = false;

                            if (nEvt == jumpNode)
                            {
                                Log.Write(LogLevel.Error, $"ImportRcp.cs: same measureEvent: Self-reference Case 2 : Part Name:{nPrt.Value.Name} Event:{((MIDISameMeasEvent)nEvt.Value).RepeatMeas}");
                                nEvt = nEvt.Next;
                                break;
                            }

                            nEvt = jumpNode;
                            continue;
                        }

                        // ★ 戻り位置をスタックに積む（元の位置の次イベント）
                        if (first) SameMeasStack.Push(nEvt.Next);

                        nEvt = jumpNode;
                        break;

                    }
                    return;

                case MIDIEventType.BarLine:
                case MIDIEventType.MetaEndOfTrack:
                    if (SameMeasStack.Count > 0)
                    {
                        nEvt = SameMeasStack.Pop();
                        return;
                    }
                    break;
            }

        jumpLabel:
            nPrt.Value.LengthTick += nEvt.Value.ST;
            nEvt = nEvt.Next;
        }

    //    public static void BuildMeasureStartNode(
    //Dictionary<(int track, int part, int meas), LinkedListNode<MIDIEvent>> measureStartNode
    //, MIDIPart prt,int t,int p)
    //    {
    //        var node = prt.Event.First;
    //        int meas = 0;

    //        measureStartNode[(t, p, meas)] = node;

    //        while (node != null)
    //        {
    //            var evt = node.Value;

    //            if (evt.Type == MIDIEventType.BarLine)
    //            {
    //                meas++;
    //                measureStartNode[(t, p, meas)] = node;
    //            }
    //            else if (evt.Type == MIDIEventType.SameMeas)
    //            {
    //                if (node.Previous == null || node.Previous.Value.Type != MIDIEventType.BarLine)
    //                {
    //                    meas++;
    //                    measureStartNode[(t, p, meas)] = node;
    //                }
    //            }
    //            else if (node.Previous != null && node.Previous.Value.Type == MIDIEventType.SameMeas)
    //            {
    //                meas++;
    //                measureStartNode[(t, p, meas)] = node;
    //            }

    //            node = node.Next;
    //        }


    //    }

        //public static void BuildMeasureStartNode(
        //    Dictionary<(int track, int part, int meas), LinkedListNode<MIDIEvent>> measureStartNode
        //    , MIDIPart prt, int t, int p)
        //{

        //    var node = prt.Event.First;
        //    int meas = 0;

        //    measureStartNode[(t, p, meas)] = node;

        //    while (node != null)
        //    {
        //        var evt = node.Value;

        //        if (evt.Type == MIDIEventType.BarLine)
        //        {
        //            if (node.Previous == null || node.Previous.Value.Type == MIDIEventType.SameMeas)
        //            {
        //                meas++;
        //                measureStartNode[(t, p, meas)] = node;
        //            }

        //            meas++;
        //            measureStartNode[(t, p, meas)] = node.Next;
        //        }
        //        else if (evt.Type == MIDIEventType.SameMeas)
        //        {
        //            if (node.Previous == null || node.Previous.Value.Type != MIDIEventType.BarLine)
        //            {
        //                meas++;
        //                measureStartNode[(t, p, meas)] = node;
        //            }
        //        }
        //        else if (node.Previous != null && node.Previous.Value.Type == MIDIEventType.SameMeas)
        //        {
        //            meas++;
        //            measureStartNode[(t, p, meas)] = node;
        //        }

        //        node = node.Next;
        //    }


        //}



    }
}
