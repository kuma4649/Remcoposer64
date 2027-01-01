using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using System.Text;

namespace Remcoposer64.Core
{
    //参考　：　http://www2s.biglobe.ne.jp/~yyagi/material/smfspec.html#TrackData

    public class ImportStandardMIDI
    {
        //ファイル名保存用
        private string fn = "";
        //SMF読込設定参照用
        private Setting setting = null;
        //ランニングステータス展開用
        private byte Bcmd = 0;
        //ランニングステータス展開用
        private int Bch = 0;
        //既にタイトルを格納済みかどうかフラグ
        private bool titleSW = false;
        //トラック毎の総合計Tick数
        int trkTick = 0;

        //コンストラクタ
        public ImportStandardMIDI(string fn, Setting setting)
        {
            this.fn = fn;
            this.setting = setting;
        }

        public MIDIProject Load()
        {
            MIDIProject prj = new MIDIProject(setting);
            MIDITrack[] trk = null;
            MIDIPart[] prtAry = null;
            int[] trkStep = null;
            byte[] bs = null;
            int trkPtr = 14;
            int trkDatLen = 0;
            int stOutDevNum = 0;//このデバイスから順にトラック（或いはチャンネル）が振られる(暫定)
            int stInDevNum = 0;

            #region ファイル読込（オンメモリバッファ）

            using (FileStream fs = new FileStream(fn, FileMode.Open, FileAccess.Read))
            {
                bs = new byte[fs.Length];
                fs.ReadExactly(bs);
                fs.Close();
            }

            #endregion

            #region ヘッダーのチェック

            if (!(bs[0] == 0x4D && bs[1] == 0x54 && bs[2] == 0x68 && bs[3] == 0x64 &&
                bs[4] == 0x00 && bs[5] == 0x00 && bs[6] == 0x00 && bs[7] == 0x06))
            {
                //不正なヘッダーであることを検知しました。
                throw new Exceptions.RcFailedOpenSMFHeaderException();
            }

            int format = bs[8] * 256 + bs[9];
            int trkLen = bs[10] * 256 + bs[11];
            int delta = bs[12] * 256 + bs[13];

            if (format == 0 && trkLen > 1)
            {
                //不正なトラック数であることを検知しました。
                throw new Exceptions.RcFailedOpenSMFTrackNumberException();
            }

            if (format >= 2)
            {
                //現在、Format2には対応していません。
                throw new Exceptions.RcFailedOpenSMFNotSupportSMF2Exception();
            }

            #endregion

            #region プロジェクトの初期設定

            prj.Information.FileFullName = fn;// Path.Combine(fn.Replace(Path.GetFileName(fn), ""), Path.GetFileNameWithoutExtension(fn));
            prj.Information.FileName = Path.GetFileNameWithoutExtension(fn);
            prj.Information.Title = Common.Common.cntNoTitle;
            prj.Information.Tempo = 120;
            prj.Information.TimeBase = delta;
            prj.Information.BeatDen = 4;
            prj.Information.BeatNum = 4;
            prj.clearAllTrackMemory();

            //トラックを準備
            if (format == 0)
            {
                trk = new MIDITrack[16];
                trkStep = new int[16];
                prtAry = new MIDIPart[16];
                for (int i = 0; i < 16; i++)
                {
                    trk[i] = new MIDITrack();
                    trk[i].Number = i;
                    trk[i].Name = string.Format(Common.Common.cntSMF0DefaultTrackName, i + 1);
                    trk[i].OutDevice = stOutDevNum;
                    trk[i].OutChannel = i;
                    trk[i].InDevice = stInDevNum;
                    trk[i].InChannel = null;
                    trkStep[i] = 0;
                    prj.insertTrack(i, trk[i]);
                    trk[i].clearAllPartMemory();
                    prtAry[i] = new MIDIPart();
                    prtAry[i].Name = string.Format(Common.Common.cntSMF0DefaultPartName, i + 1);
                    trk[i].insertPart(0, prtAry[i]);
                    //prtAry[i].insertEventNode(null, 0, MIDIEventType.NoteOff, new byte[3] { 0x80, 60, 0 }, 100);
                }
            }
            else
            {
                trk = new MIDITrack[trkLen];
                prtAry = new MIDIPart[trkLen];
                trkStep = new int[trkLen];
                for (int i = 0; i < trkLen; i++)
                {
                    trk[i] = new MIDITrack();
                    trk[i].Number = i;
                    trk[i].Name = (i == 0)
                        ? Common.Common.cntSMF1ConductorTrackName
                        : string.Format(Common.Common.cntSMF1DefaultTrackName, i + 1);
                    trk[i].OutDevice = 0;// i / 16;
                    trk[i].OutChannel = i % 16;
                    trk[i].InDevice = i / 16;
                    trk[i].InChannel = null;
                    trkStep[i] = 0;
                    prj.insertTrack(i, trk[i]);
                    trk[i].clearAllPartMemory();
                    prtAry[i] = new MIDIPart();
                    prtAry[i].Name = string.Format(Common.Common.cntSMF1DefaultPartName, i + 1);
                    trk[i].insertPart(0, prtAry[i]);
                    //prtAry[i].insertEventNode(null, 0, MIDIEventType.NoteOff, new byte[3] { 0x80, 60, 0 }, 100);
                }
            }

            #endregion

            #region SMF解析メインループ

            for (int trkNum = 0; trkNum < trkLen; trkNum++)
            {
                trkTick = 0;
                for (int i = 0; i < trkStep.Length; i++)
                {
                    trkStep[i] = 0;
                }

                // ヘッダーのチェック
                if (!(bs[trkPtr] == 0x4D && bs[trkPtr + 1] == 0x54 && bs[trkPtr + 2] == 0x72 && bs[trkPtr + 3] == 0x6B))
                {
                    //不正なヘッダーを検知しました
                    throw new Exceptions.RcFailedOpenSMFHeaderException();
                }
                trkPtr += 4;
                //トラックの大きさをゲット
                trkDatLen = bs[trkPtr] * 0x1000000 + bs[trkPtr + 1] * 0x10000 + bs[trkPtr + 2] * 0x100 + bs[trkPtr + 3] + trkPtr + 4;
                trkPtr += 4;

                bool TrkEnd = false;
                do
                {
                    //デルタ取得
                    delta = getDelta(ref trkPtr, bs, null);
                    for (int i = 0; i < trkStep.Length; i++)
                    {
                        trkStep[i] += delta;
                    }
                    trkTick += delta;
                    int ch = 0;
                    //コマンド取得
                    byte cmd = bs[trkPtr];
                    //MIDIメッセージ取得
                    byte[] msg = null;
                    switch (cmd)
                    {
                        case 0xF0:
                            trkPtr++;
                            msg = SysExEvent(0xF0, ref trkPtr, bs);
                            break;
                        case 0xF7:
                            trkPtr++;
                            msg = SysExEvent(0xF7, ref trkPtr, bs);
                            break;
                        case 0xFF:
                            trkPtr++;
                            cmd = bs[trkPtr];
                            if (cmd == 0x2f)
                                TrkEnd = true;
                            msg = MetaEvent(prj, trk[(format == 0) ? 0 : trkNum], format, ref trkPtr, ref stOutDevNum, bs);
                            break;
                        default:
                            msg = setMIDIEvent(ref cmd, ref ch, ref trkPtr, bs);
                            if (format == 1)
                            {
                                //trk[trkNum].OutDevice = trkNum / 16;// stOutDevNum;
                                trk[trkNum].OutChannel = ch;
                            }
                            break;
                    }

                    int num = (format != 0) ? trkNum : ch;

                    // 直前のイベントのSTに経過したTick値をここでセットする
                    LinkedListNode<MIDIEvent> evt = prtAry[num].getEndEventNode();
                    if (evt != null)
                    {
                        //if (evt.Value.Type == MIDIEventType.Memo || evt.Value.Type==MIDIEventType.MetaTrackName)
                        //{
                        //    if (trkStep[num] != 0)
                        //    {
                        //        if (!TrkEnd)
                        //        {
                        //            evt = ImportHelper.insertEventNode(prtAry[num], evt, trkStep[num], (MIDIEventType)0x90, [0x90, 60, 0], 0);
                        //        }
                        //    }
                        //}
                        //else
                        {
                            evt.Value.ST = trkStep[num];
                        }
                    }
                    else
                    {
                        // トラック最初が休符の場合を対策
                        if (trkStep[num] != 0)
                        {
                            MIDINoteEvent n = new MIDINoteEvent();
                            n.ST = trkStep[num];
                            evt = new LinkedListNode<MIDIEvent>(n);
                            if (!TrkEnd)
                            {
                                ImportHelper.insertEventNode(prtAry[num], evt, trkStep[num], (MIDIEventType)0x80, [0x80, 60, 0], 0);
                            }
                            evt = null;
                        }
                    }

                    if (!TrkEnd)
                    {
                        // 調号: 時刻0は曲の初期キー、途中のものは KeyChange イベントにする
                        MIDIEventType eventType = (MIDIEventType)cmd;
                        bool isInitialKey = false;
                        if (cmd == 0x59 && msg != null && msg.Length >= 4)
                        {
                            if (trkTick == 0)
                            {
                                prj.Information.KeySignature = msg[2] + msg[3] * 0x100;
                                prj.Information.Key = MidiKeySignature.ToKeyChangeValue((sbyte)msg[2], msg[3]);
                                isInitialKey = true; // 初期キーはイベントにしない
                            }
                            else
                            {
                                eventType = MIDIEventType.KeyChange;
                            }
                        }
                        if (!isInitialKey)
                            ImportHelper.insertEventNode(prtAry[num], evt, 0, eventType, msg, 100);
                    }
                    else
                    {
                        //トラックが終わりになったとき
                        if (format != 0)
                        {
                            //Format1の時は、現在のトラックのみにEndOfTrackを挿入する
                            //prtAry[num].insertEventNode(evt, 0, MIDIEventType.MetaEndOfTrack, null);

                        }
                        else
                        {
                            //Format0の時は全トラックにEndOfTrackを挿入する
                            for (int i = 0; i < prtAry.Length; i++)
                            {
                                LinkedListNode<MIDIEvent> ev = prtAry[i].getEndEventNode();
                                if (ev != null) ev.Value.ST = trkStep[i];
                                //prtAry[i].insertEventNode(ev, 0, MIDIEventType.MetaEndOfTrack, null);
                            }
                        }
                    }
                    trkStep[num] = 0;

                } while (trkPtr < trkDatLen && !TrkEnd);
            }

            #endregion

            #region gatetime調整
            //RemcoposerはRCP形式の為、NoteONとNoteOFFを同一のイベントで表現する
            //一方、SMFはNoteONとOFFが別イベントとして記録されている為、それをまとめる必要がある

            LinkedListNode<MIDITrack> track = prj.getStartTrackNode();
            while (track != null)
            {
                try
                {
                    LinkedListNode<MIDIPart> prt = track.Value.getStartPartNode();
                    if (prt == null) break;
                    LinkedListNode<MIDIEvent> evt = prt.Value.getStartEventNode();
                    int gt = 0;
                    while (evt != null)
                    {
                        //NoteONイベントを探す
                        if (evt.Value.Type != MIDIEventType.NoteON)
                        {
                            evt = prt.Value.getNextEventNode(evt);
                            continue;
                        }
                        //NoteONイベントが見つかったのでNoteOFFイベントを探す
                        gt = evt.Value.ST;
                        LinkedListNode<MIDIEvent> evt2 = prt.Value.getNextEventNode(evt);
                        LinkedListNode<MIDIEvent> oldEvt2 = evt;
                        while (evt2 != null)
                        {
                            if (evt2.Value.Type == MIDIEventType.NoteOff || (evt2.Value.Type == MIDIEventType.NoteON && evt2.Value.MIDIMessage[2] == 0))
                            {
                                if (evt.Value.MIDIMessage[1] == evt2.Value.MIDIMessage[1])
                                {
                                    //見つけた
                                    break;
                                }
                            }
                            //NoteOFFが見つかるまでのイベントのGateTimeを加算し続ける
                            gt += evt2.Value.ST;
                            oldEvt2 = evt2;
                            evt2 = prt.Value.getNextEventNode(evt2);
                        }
                        //ループを抜けた時にOFFイベントを見つけていなければとりあえずGateTimeを1にしてしまう
                        if (evt2 == null)
                        {
                            gt = 1;
                        }
                        else
                        {
                            //OFFイベントを見つけていればそれをクリア
                            prt.Value.clearEventNode(evt2);
                        }
                        //NoteONのGateTimeを更新
                        ((MIDINoteEvent)evt.Value).GT = gt;
                        if (evt2 != null)
                        {
                            oldEvt2.Value.ST += evt2.Value.ST;
                        }
                        else
                        {
                            Log.Write(LogLevel.Warning, "Not found NoteOFF event.Track Number:{0}", track.Value.Number);
                        }
                        //次のNoteONイベント探しの旅へ
                        evt = prt.Value.getNextEventNode(evt);
                    }
                }
                catch (Exception ex)
                {
                    Log.ForcedWrite(ex);
                    throw;
                }

                track = prj.getNextTrackNode(track);
            }

            #endregion

            #region イベント調整

            track = prj.getStartTrackNode();
            while (track != null)
            {
                try
                {
                    LinkedListNode<MIDIPart> prt = track.Value.getStartPartNode();
                    int sysExCount = 0;
                    while (prt != null)
                    {
                        LinkedListNode<MIDIEvent> eventNode = prt.Value.getStartEventNode();
                        while (eventNode != null)
                        {
                            MIDIEvent ev = eventNode.Value;
                            Encoding encoding;
                            byte[] bytes;
                            string strFromByte;
                            switch (ev.Type)
                            {
                                case MIDIEventType.NoteON:
                                    ((MIDINoteEvent)ev).KeyNumber = ev.MIDIMessage[1];
                                    ((MIDINoteEvent)ev).Vel = ev.MIDIMessage[2];
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.NoteOff:
                                    ((MIDINoteEvent)ev).KeyNumber = ev.MIDIMessage[1];
                                    ((MIDINoteEvent)ev).GT = 0;
                                    ((MIDINoteEvent)ev).Vel = ev.MIDIMessage[2];
                                    ev.Type = MIDIEventType.NoteON;
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.ControlChange:
                                    ((MIDIControlChangeEvent)ev).ControllerNumber = ev.MIDIMessage[1];
                                    ((MIDIControlChangeEvent)ev).ControllerValue = ev.MIDIMessage[2];
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.ProgramChange:
                                    ((MIDIProgramChangeEvent)ev).ProgramNumber = ev.MIDIMessage[1];
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.PitchBend:
                                    ((MIDIPitchBendEvent)ev).PitchValue = (short)((ev.MIDIMessage[2] << 7) | ev.MIDIMessage[1]);
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.MetaTextEvent:
                                    ev.Type = MIDIEventType.Memo;

                                    bytes = new byte[ev.MIDIMessage.Length - 2];
                                    Array.Copy(ev.MIDIMessage, 2, bytes, 0, ev.MIDIMessage.Length - 2);

                                    encoding = Common.Common.GetCode(ev.MIDIMessage, 2, ev.MIDIMessage.Length - 2);
                                    if(encoding == null) encoding = Encoding.UTF8;
                                    strFromByte = encoding.GetString(bytes).Replace("\0", "");
                                    ((MIDIMemoEvent)ev).Text = strFromByte;
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.MetaTrackName:
                                    ev.Type = MIDIEventType.Memo;

                                    bytes = new byte[ev.MIDIMessage.Length - 2];
                                    Array.Copy(ev.MIDIMessage, 2, bytes, 0, ev.MIDIMessage.Length - 2);

                                    encoding = Common.Common.GetCode(ev.MIDIMessage, 2, ev.MIDIMessage.Length - 2);
                                    if (encoding == null) encoding = Encoding.UTF8;
                                    strFromByte = encoding.GetString(bytes).Replace("\0", "");
                                    ((MIDIMemoEvent)ev).Text = strFromByte;
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.MetaProgramName:
                                    ev.Type = MIDIEventType.Memo;

                                    bytes = new byte[ev.MIDIMessage.Length - 2];
                                    Array.Copy(ev.MIDIMessage, 2, bytes, 0, ev.MIDIMessage.Length - 2);

                                    encoding = Common.Common.GetCode(ev.MIDIMessage, 2, ev.MIDIMessage.Length - 2);
                                    if (encoding == null) encoding = Encoding.UTF8;
                                    strFromByte = encoding.GetString(bytes).Replace("\0", "");
                                    ((MIDIMemoEvent)ev).Text = strFromByte;
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.MetaCopyrightNotice:
                                    ev.Type = MIDIEventType.Memo;

                                    bytes = new byte[ev.MIDIMessage.Length - 2];
                                    Array.Copy(ev.MIDIMessage, 2, bytes, 0, ev.MIDIMessage.Length - 2);

                                    encoding = Common.Common.GetCode(ev.MIDIMessage, 2, ev.MIDIMessage.Length - 2);
                                    if (encoding == null) encoding = Encoding.UTF8;
                                    strFromByte = encoding.GetString(bytes).Replace("\0", "");
                                    ((MIDIMemoEvent)ev).Text = strFromByte;
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.SysExF0:
                                    ((MIDISysExEvent)ev).Data = ev.MIDIMessage;
                                    ((MIDISysExEvent)ev).Name = $"No.{sysExCount}";
                                    sysExCount++;
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.MetaTempo:
                                    ev.Type = MIDIEventType.MetaTempo;
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.MetaTimeSignature:
                                    break;
                                case MIDIEventType.KeyChange:
                                    break;
                                case MIDIEventType.BarLine:
                                    break;
                                case MIDIEventType.MetaSMPTEOffset:
                                    break;
                                case MIDIEventType.MetaMarker:
                                    bytes = new byte[ev.MIDIMessage.Length - 2];
                                    Array.Copy(ev.MIDIMessage, 2, bytes, 0, ev.MIDIMessage.Length - 2);

                                    encoding = Common.Common.GetCode(ev.MIDIMessage, 2, ev.MIDIMessage.Length - 2);
                                    if (encoding == null) encoding = Encoding.UTF8;
                                    strFromByte = encoding.GetString(bytes).Replace("\0", "");
                                    ((MIDIMarkerEvent)ev).Text = strFromByte;
                                    ev.MIDIMessage = null;
                                    break;
                                case MIDIEventType.MetaPortPrefix:
                                    ((MIDIPortPrefixEvent)ev).PortNumber = ev.MIDIMessage[2];
                                    break;
                                default:
                                    Log.Write(LogLevel.Warning, $" ImportStandardMIDI.cs : 変換時の未実装イベントタイプ:{ev.Type}");
                                    break;
                            }
                            eventNode = prt.Value.getNextEventNode(eventNode);
                        }
                        ImportHelper.insertEventNode(prt.Value, null, 0, MIDIEventType.MetaEndOfTrack, null);
                        prt = track.Value.getNextPartNode(prt);
                    }
                }
                catch (Exception ex)
                {
                    Log.ForcedWrite(ex);
                    throw;
                }

                track = prj.getNextTrackNode(track);
            }


            #endregion

            #region Memo/Markerイベント調整

            track = prj.getStartTrackNode();
            while (track != null)
            {
                try
                {
                    LinkedListNode<MIDIPart> prt = track.Value.getStartPartNode();
                    while (prt != null)
                    {
                        LinkedListNode<MIDIEvent> eventNode = prt.Value.getStartEventNode();
                        while (eventNode != null)
                        {
                            if ((eventNode.Value.Type != MIDIEventType.Memo 
                                && eventNode.Value.Type != MIDIEventType.MetaMarker
                                && eventNode.Value.Type != MIDIEventType.KeyChange
                                && eventNode.Value.Type != MIDIEventType.BarLine
                                ) || eventNode.Value.ST == 0)
                            {
                                eventNode = eventNode.Next;
                                continue;
                            }

                            int st = eventNode.Value.ST;
                            eventNode.Value.ST = 0;
                            
                            if (eventNode.Value.Type == MIDIEventType.BarLine)
                            {
                                LinkedListNode<MIDIEvent> nextNode = eventNode.Next;
                                prt.Value.Event.Remove(eventNode);
                                eventNode = ImportHelper.insertEventNode(prt.Value, nextNode, st, (MIDIEventType)0x90, [0x90, 0, 0], 0);// RemcoではGT0のノートオンはＭＩＤＩに送信されない(RCP系の仕様)
                                eventNode = nextNode;
                            }
                            else
                            {
                                eventNode = ImportHelper.insertEventNode(prt.Value, eventNode, st, (MIDIEventType)0x90, [0x90, 0, 0], 0);// RemcoではGT0のノートオンはＭＩＤＩに送信されない(RCP系の仕様)
                                eventNode = eventNode.Next;
                            }
                        }

                        prt = track.Value.getNextPartNode(prt);
                    }
                }
                catch (Exception ex)
                {
                    Log.ForcedWrite(ex);
                    throw;
                }

                track = prj.getNextTrackNode(track);
            }


            #endregion

            #region 小節線の追加

            track = prj.getStartTrackNode();
            while (track != null)
            {
                int beatDen = prj.Information.BeatDen;//分母
                int beatMol = prj.Information.BeatNum;//分子

                try
                {

                    LinkedListNode<MIDIPart> prt = track.Value.getStartPartNode();
                    Dictionary<int, ActiveNote> dicActiveNote = new Dictionary<int, ActiveNote>();

                    while (prt != null)
                    {
                        int sum = 0;
                        LinkedListNode<MIDIEvent> eventNode = prt.Value.getStartEventNode();
                        while (eventNode != null)
                        {
                            MIDIEvent ev = eventNode.Value;

                            // noteイベントの時は発音リストに加える
                            if (ev.Type == MIDIEventType.NoteON && ((MIDINoteEvent)ev).GT > 0)
                            {
                                if (dicActiveNote.ContainsKey(((MIDINoteEvent)ev).KeyNumber))
                                    dicActiveNote[((MIDINoteEvent)ev).KeyNumber] = new ActiveNote(((MIDINoteEvent)ev).GT, eventNode);
                                else
                                    dicActiveNote.Add(((MIDINoteEvent)ev).KeyNumber, new ActiveNote(((MIDINoteEvent)ev).GT, eventNode));
                            }



                            int beforeSum = sum;
                            sum += ev.ST;

                            // 小節線が入るtickを計算する(拍子が変わる可能性がある(今はTBD)ため毎回計算する必要あり)
                            int measureLen = prj.Information.TimeBase * 4 / beatDen * beatMol;

                            if (sum < measureLen)
                            {
                                UpdateActiveNoteRemainGT(dicActiveNote, ev.ST);

                                eventNode = prt.Value.getNextEventNode(eventNode);
                                continue;
                            }


                            // 合計sumが小節線の位置に到達している間は分割処理を実施する

                            // 直近のイベントが小節を跨ぐかどうか判定しておく
                            bool crossedMeasure = false;
                            if (sum > measureLen)
                            {
                                // 直前のイベントのSTを調整
                                ev.ST = measureLen - beforeSum;
                                crossedMeasure = true;
                                sum -= measureLen;
                            }

                            UpdateActiveNoteRemainGT(dicActiveNote, ev.ST);

                            bool firstMeasureSplit = true;
                            while (sum > 0)
                            {

                                // 小節線を挿入
                                LinkedListNode<MIDIEvent> barLineNode = ImportHelper.insertEventNode(prt.Value, eventNode, 0, MIDIEventType.BarLine, null);
                                MIDIBarLineEvent barLineEvent = (MIDIBarLineEvent)barLineNode.Value;

                                eventNode = barLineNode;
                                ev = eventNode.Value;

                                int st = 0;

                                if (crossedMeasure)
                                {
                                    st = Math.Min(sum, measureLen);

                                    if (dicActiveNote.Keys.Count < 1)
                                    {
                                        // 休符 (remcoposer64では GT:0 Vel:0 のNoteOnを休符として扱う)
                                        LinkedListNode<MIDIEvent> restNoteNode = ImportHelper.insertEventNode(prt.Value, eventNode, 0, MIDIEventType.NoteON, null);
                                        ((MIDINoteEvent)restNoteNode.Value).KeyNumber = 0;
                                        ((MIDINoteEvent)restNoteNode.Value).ST = st;
                                        ((MIDINoteEvent)restNoteNode.Value).GT = 0;
                                        ((MIDINoteEvent)restNoteNode.Value).Vel = 0;
                                        eventNode = restNoteNode;
                                        ev = eventNode.Value;
                                    }
                                    else
                                    {
                                        var notes = dicActiveNote.Values.ToList();
                                        for (int i = 0; i < notes.Count; i++)
                                        {
                                            ActiveNote item = notes[i];
                                            if (firstMeasureSplit) ((MIDINoteEvent)item.NoteNode.Value).GT = item.OriginalGT - item.RemainGT + 1; 
                                            LinkedListNode<MIDIEvent> activetNoteNode = ImportHelper.insertEventNode(prt.Value, eventNode, 0, MIDIEventType.NoteON, null);
                                            ((MIDINoteEvent)activetNoteNode.Value).KeyNumber = ((MIDINoteEvent)item.NoteNode.Value).KeyNumber;
                                            ((MIDINoteEvent)activetNoteNode.Value).ST = (i == notes.Count - 1) ? st : 0;
                                            ((MIDINoteEvent)activetNoteNode.Value).GT = Math.Min(item.RemainGT, measureLen + 1);
                                            ((MIDINoteEvent)activetNoteNode.Value).Vel = ((MIDINoteEvent)item.NoteNode.Value).Vel;
                                            eventNode = activetNoteNode;
                                            ev = eventNode.Value;

                                        }
                                        firstMeasureSplit = false;
                                    }
                                }

                                UpdateActiveNoteRemainGT(dicActiveNote, st);


                                if (sum < measureLen) 
                                    break;

                                sum -= measureLen;

                                if (sum == 0 && crossedMeasure)
                                {
                                    // 小節線を挿入
                                    barLineNode = ImportHelper.insertEventNode(prt.Value, eventNode, 0, MIDIEventType.BarLine, null);
                                    barLineEvent = (MIDIBarLineEvent)barLineNode.Value;

                                    eventNode = barLineNode;
                                    ev = eventNode.Value;
                                }
                            }

                            eventNode = prt.Value.getNextEventNode(eventNode);

                        }
                        prt = track.Value.getNextPartNode(prt);
                    }
                }
                catch (Exception ex)
                {
                    Log.ForcedWrite(ex);
                    throw;
                }

                track = prj.getNextTrackNode(track);
            }

            #endregion

            #region そのた

            track = prj.getStartTrackNode();
            while (track != null)
            {

                try
                {

                    LinkedListNode<MIDIPart> prt = track.Value.getStartPartNode();
                    Dictionary<int, ActiveNote> dicActiveNote = new Dictionary<int, ActiveNote>();

                    while (prt != null)
                    {
                        prt.Value.LengthTick = 0;
                        LinkedListNode<MIDIEvent> eventNode = prt.Value.getStartEventNode();
                        while (eventNode != null)
                        {
                            MIDIEvent ev = eventNode.Value;
                            prt.Value.LengthTick += ev.ST;
                            eventNode = prt.Value.getNextEventNode(eventNode);

                        }
                        prt = track.Value.getNextPartNode(prt);
                    }
                }
                catch (Exception ex)
                {
                    Log.ForcedWrite(ex);
                    throw;
                }

                track = prj.getNextTrackNode(track);
            }

            #endregion

            if (format == 0) prj.Information.MaxLengthMIDIOut = stOutDevNum + 1;
            else prj.Information.MaxLengthMIDIOut = trkLen / 16 + 1;

            return prj;
        }

        class ActiveNote
        {
            public int OriginalGT;
            public int RemainGT;
            public LinkedListNode<MIDIEvent> NoteNode;

            public ActiveNote(int gT, LinkedListNode<MIDIEvent> eventNode)
            {
                OriginalGT = gT;
                RemainGT = gT;
                NoteNode = eventNode;
            }
        }

        private static void UpdateActiveNoteRemainGT(
            Dictionary<int, ActiveNote> dicActiveNote,
            int tick)
        {
            List<int> removeKeys = new();

            foreach (int key in dicActiveNote.Keys)
            {
                ActiveNote note = dicActiveNote[key];

                note.RemainGT -= tick;

                if (note.RemainGT <= 0)
                    removeKeys.Add(key);
            }

            foreach (int key in removeKeys)
            {
                dicActiveNote.Remove(key);
            }
        }

        private int getDelta(ref int trkPtr, byte[] bs, List<byte> msg)
        {
            int delta = 0;
            bool flg = true;
            do
            {
                if (msg != null) msg.Add(bs[trkPtr]);
                delta = delta * 0x80 + (bs[trkPtr] & 0x7f);
                if ((bs[trkPtr] & 0x80) == 0)
                {
                    flg = false;
                }
                trkPtr++;
            } while (flg);

            return delta;
        }

        private byte[] SysExEvent(byte cmd, ref int trkPtr, byte[] bs)
        {
            List<byte> msg = new List<byte>();
            int len = (int)bs[trkPtr++];
            msg.Add(cmd);
            for (int i = 0; i < len; i++)
            {
                msg.Add(bs[trkPtr++]);
            }

            return msg.ToArray();
        }

        private byte[] setMIDIEvent(ref byte cmd, ref int ch, ref int trkPtr, byte[] bs)
        {
            List<byte> msg = new List<byte>();
            if ((cmd & 0x80) != 0)
            {
                trkPtr++;
                Bcmd = (byte)(cmd & 0xf0);
                Bch = (cmd & 0x0f);
                cmd = Bcmd;
                ch = Bch;
            }
            else
            {
                //ランニングステータス発動
                cmd = Bcmd;
                ch = Bch;
            }
            msg.Add(cmd);
            msg.Add(bs[trkPtr++]);
            if (cmd != 0xC0 && cmd != 0xD0)
            {
                msg.Add(bs[trkPtr++]);
            }

            return msg.ToArray();
        }

        private byte[] MetaEvent(MIDIProject prj, MIDITrack trk, int format, ref int trkPtr, ref int stDevNum, byte[] bs)
        {
            List<byte> msg = new List<byte>();
            List<byte> nam = new List<byte>();

            byte cmd = bs[trkPtr++];
            msg.Add(cmd);
            int len = getDelta(ref trkPtr, bs, msg);
            for (int i = 0; i < len; i++)
            {
                byte b = bs[trkPtr++];
                nam.Add(b);
                msg.Add(b);
            }

            string strFromByte = "";
            Encoding enc;

            switch (cmd)
            {
                case 0x01://テキスト
                    enc = Common.Common.GetCode(nam.ToArray());
                    if (enc == null) enc = Encoding.UTF8;
                    strFromByte = enc.GetString(nam.ToArray()).Replace("\0", "");
                    break;
                case 0x02://著作権表示
                    enc = Common.Common.GetCode(nam.ToArray());
                    if (enc == null) enc = Encoding.UTF8;
                    strFromByte = enc.GetString(nam.ToArray()).Replace("\0", "");
                    prj.Information.Copyright = strFromByte;
                    break;
                case 0x03://曲名或いはトラック名
                    enc = Common.Common.GetCode(nam.ToArray());
                    if (enc == null) enc = Encoding.UTF8;
                    strFromByte = enc.GetString(nam.ToArray()).Replace("\0", "");
                    if ((format == 0 || (format == 1 && trk.Number == 0)) && !titleSW)
                    {
                        prj.Information.Title = strFromByte;
                        titleSW = true;
                    }
                    else
                    {
                        trk.Name = strFromByte;
                    }
                    break;
                case 0x04://楽器名
                    enc = Common.Common.GetCode(nam.ToArray());
                    if (enc == null) enc = Encoding.UTF8;
                    strFromByte = enc.GetString(nam.ToArray()).Replace("\0", "");
                    trk.Name = strFromByte;
                    break;
                case 0x05://歌詞
                    enc = Common.Common.GetCode(nam.ToArray());
                    if (enc == null) enc = Encoding.UTF8;
                    strFromByte = enc.GetString(nam.ToArray()).Replace("\0", "");
                    break;
                case 0x06://マーカー
                case 0x07://キューポイント 
                case 0x08://プログラム名 (音色名) 
                case 0x09://デバイス名 (音源名) 
                    enc = Common.Common.GetCode(nam.ToArray());
                    if (enc == null) enc = Encoding.UTF8;
                    strFromByte = enc.GetString(nam.ToArray()).Replace("\0", "");
                    break;
                case 0x20://MIDIチャンネルプリフィックス
                    if (format == 1 && msg.Count > 1)
                    {
                        stDevNum = nam[0];
                        trk.OutChannel = stDevNum;
                    }
                    break;
                case 0x21://出力 PortPrefix
                    if (format == 1 && msg.Count > 1)
                    {
                        stDevNum = nam[0];
                        trk.OutDevice = stDevNum;
                    }
                    break;
                case 0x2f://トラックの終端
                    // 無視する
                    break;
                case 0x51://テンポ
                    prj.Information.Tempo = 60000000 / (nam[0] * 0x10000 + nam[1] * 0x100 + nam[2]);
                    break;
                case 0x54://SMPTE オフセット
                    // 無視する
                    break;
                case 0x58://TimeSignature(拍子)
                    if (trkTick == 0)
                    {
                        prj.Information.BeatNum = (int)nam[0]; //分子
                        prj.Information.BeatDen = (int)Math.Pow(2.0, (double)nam[1]); //分母
                    }
                    break;
                case 0x59://KeySignature(調号)
                    // 時刻によって扱いが変わるので、呼び出し元で処理する
                    break;
                case 0x7F://シーケンサー特定メタイベント
                    if (msg.Count > 5
                        && msg[1] == 0x04
                        && msg[2] == 0x43
                        && msg[3] == 0x00
                        && msg[4] == 0x01)
                    {
                        //YAMAHA独自のMIDIポート指定
                        trk.OutDevice = msg[5];
                    }
                    break;
                default:
                    Log.Write(LogLevel.Warning, $"Not support Meta event type ={cmd}");
                    break;
            }

            return msg.ToArray();
        }

    }
}
