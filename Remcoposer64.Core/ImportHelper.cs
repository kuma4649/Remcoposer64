using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.Core
{
    public static class ImportHelper
    {
        /// <summary>
        /// 指定されたイベントの後ろにイベントを挿入する
        /// </summary>
        /// <param name="TargetEvent">このイベントの後ろに新たに入る</param>
        /// <param name="Step">Step値</param>
        /// <param name="EventType">イベントタイプ</param>
        /// <param name="MIDImessage">MIDIメッセージ(Chは0固定であること)</param>
        /// <returns>新たに挿入したイベント</returns>
        public static LinkedListNode<MIDIEvent> insertEventNode(MIDIPart prt, LinkedListNode<MIDIEvent> TargetEvent, int Step, MIDIEventType EventType, byte[] MIDImessage)
        {
            //if (MIDImessage == null) return null;
            MIDIEvent eve = Remcoposer64.ProjectData.Events.MIDIEventsFactory.CreateMIDIEvent(EventType);
            eve.Type = EventType;
            eve.MIDIMessage = MIDImessage;
            eve.MIDIMessageLst = null;
            eve.ST = Step;

            if (eve is MIDIMemoEvent)
            {
                // この経路のコメントは RCP/G36 専用なので Shift-JIS 固定 (半角カナの誤判定を防ぐ)
                Encoding encoding = Encoding.GetEncoding(932);
                string strFromByte = encoding.GetString(MIDImessage).Replace("\0", "");
                ((MIDIMemoEvent)eve).Text = strFromByte;
            }
            if (eve is MIDIMarkerEvent)
            {
                Encoding encoding = Common.Common.GetCode(MIDImessage, 0, MIDImessage.Length);
                if (encoding == null) encoding = Encoding.UTF8;
                string strFromByte = encoding.GetString(MIDImessage).Replace("\0", "");
                ((MIDIMarkerEvent)eve).Text = strFromByte;
            }

            return prt.insertEve(TargetEvent, Step, eve);
        }

        /// <summary>
        /// 指定されたイベントの後ろにイベントを挿入する
        /// </summary>
        /// <param name="TargetEvent">このイベントの後ろに新たに入る</param>
        /// <param name="Step">Step値</param>
        /// <param name="EventType">イベントタイプ</param>
        /// <param name="MIDImessage">MIDIメッセージ(Chは0固定であること)</param>
        /// <param name="gt">ゲートタイム</param>
        /// <returns>新たに挿入したイベント</returns>
        public static LinkedListNode<MIDIEvent> insertEventNode(MIDIPart prt, LinkedListNode<MIDIEvent> TargetEvent, int Step, MIDIEventType EventType, byte[] MIDImessage, int gt)
        {
            //if (MIDImessage == null || MIDImessage.Length<1) return null;
            MIDIEvent eve = Remcoposer64.ProjectData.Events.MIDIEventsFactory.CreateMIDIEvent(EventType);
            eve.Type = EventType;
            eve.MIDIMessage = MIDImessage;
            eve.MIDIMessageLst = null;
            eve.ST = Step;
            if (eve is MIDINoteEvent)
            {
                ((MIDINoteEvent)eve).KeyNumber = MIDImessage[1];
                ((MIDINoteEvent)eve).GT = gt;
                ((MIDINoteEvent)eve).Vel = MIDImessage[2];
            }
            else if (eve is MIDITempoEvent)
            {
                ((MIDITempoEvent)eve).TempoValue = 60000000 / (eve.MIDIMessage[2] * 0x10000 + eve.MIDIMessage[3] * 0x100 + eve.MIDIMessage[4]);
            }
            else if (eve is MIDIControlChangeEvent)
            {
                ((MIDIControlChangeEvent)eve).ControllerNumber = MIDImessage[1];
                ((MIDIControlChangeEvent)eve).ControllerValue = MIDImessage[2];
            }
            else if (eve is MIDIProgramChangeEvent)
            {
                ((MIDIProgramChangeEvent)eve).ProgramNumber = MIDImessage[1];
            }
            else if (eve is MIDIChannelPressureEvent)
            {
                ((MIDIChannelPressureEvent)eve).PressureValue = MIDImessage[1];
            }
            else if (eve is MIDIPolyphonicKeyPressureEvent)
            {
                ((MIDIPolyphonicKeyPressureEvent)eve).KeyNumber = MIDImessage[1];
                ((MIDIPolyphonicKeyPressureEvent)eve).PressureValue = MIDImessage[2];
            }
            else if (eve is MIDIKeyChangeEvent)
            {
                // SMF の Key Signature: [0x59, len, sf, mi]
                ((MIDIKeyChangeEvent)eve).KeyValue = MidiKeySignature.ToKeyChangeValue((sbyte)MIDImessage[2], MIDImessage[3]);
            }
            else if (eve is MIDIPitchBendEvent)
            {
                ((MIDIPitchBendEvent)eve).PitchValue = (short)((MIDImessage[2] << 7) | MIDImessage[1]);
            }
            else if (eve is MIDIBarLineEvent)
            {
                ;
                if (eve.Type == MIDIEventType.MetaTimeSignature)
                {
                    //
                    eve.Type = MIDIEventType.BarLine;
                }
            }
            else if (eve is MIDIMemoEvent)
            {
                if (eve.Type == MIDIEventType.MetaLyric)
                {
                    eve.Type = MIDIEventType.Memo;
                }
                if (MIDImessage.Length > 2)
                {
                    Encoding encoding = Common.Common.GetCode(MIDImessage, 2, MIDImessage.Length - 2);
                    if (encoding == null) encoding = Encoding.UTF8;
                    string strFromByte = encoding.GetString(MIDImessage, 2, MIDImessage.Length - 2).Replace("\0", "");
                    ((MIDIMemoEvent)eve).Text = strFromByte;
                }
                else
                {
                    ((MIDIMemoEvent)eve).Text = "";
                }
            }
            else if (eve is MIDIMarkerEvent)
            {
                eve.Type = MIDIEventType.MetaMarker;

                if (MIDImessage.Length > 2)
                {
                    Encoding encoding = Common.Common.GetCode(MIDImessage, 2, MIDImessage.Length - 2);
                    if (encoding == null) encoding = Encoding.UTF8;
                    string strFromByte = encoding.GetString(MIDImessage, 2, MIDImessage.Length - 2).Replace("\0", "");
                    ((MIDIMarkerEvent)eve).Text = strFromByte;
                }
                else
                {
                    ((MIDIMarkerEvent)eve).Text = "";
                }
            }

            return prt.insertEve(TargetEvent, Step, eve);
        }

        /// <summary>
        /// 指定されたイベントの後ろにイベントを挿入する
        /// </summary>
        /// <param name="TargetEvent">このイベントの後ろに新たに入る</param>
        /// <param name="Step">Step値</param>
        /// <param name="EventType">イベントタイプ</param>
        /// <param name="MIDImessageLst">MIDIメッセージ</param>
        /// <returns>新たに挿入したイベント</returns>
        public static LinkedListNode<MIDIEvent> insertSpEventNode(MIDIPart prt, LinkedListNode<MIDIEvent> TargetEvent, int Step, MIDISpEventType EventType, byte[][] MIDImessageLst)
        {
            if (MIDImessageLst == null) return null;
            int enm = (byte)EventType + 0x100;
            MIDIEvent eve = Remcoposer64.ProjectData.Events.MIDIEventsFactory.CreateMIDIEvent((MIDIEventType)enm);
            eve.MIDIMessage = new byte[1] { (byte)EventType };
            eve.MIDIMessageLst = MIDImessageLst;
            eve.ST = Step;
            if (eve.Type == MIDIEventType.RolandDevice)
            {
                ((MIDIRolandDeviceEvent)eve).RolandDev_gt = eve.MIDIMessageLst[0][0];
                ((MIDIRolandDeviceEvent)eve).RolandDev_vel = eve.MIDIMessageLst[0][1];
            }
            else if (eve.Type == MIDIEventType.RolandBase)
            {
                ((MIDIRolandBaseEvent)eve).RolandBase_gt = eve.MIDIMessageLst[0][0];
                ((MIDIRolandBaseEvent)eve).RolandBase_vel = eve.MIDIMessageLst[0][1];
            }
            else if (eve.Type == MIDIEventType.RolandPara)
            {
                ((MIDIRolandParaEvent)eve).RolandPara_gt = eve.MIDIMessageLst[0][0];
                ((MIDIRolandParaEvent)eve).RolandPara_vel = eve.MIDIMessageLst[0][1];
            }
            else if (eve.Type == MIDIEventType.YamahaBase)
            {
                ((MIDIYamahaBaseEvent)eve).YamahaBase_gt = eve.MIDIMessageLst[0][0];
                ((MIDIYamahaBaseEvent)eve).YamahaBase_vel = eve.MIDIMessageLst[0][1];
            }
            else if (eve.Type == MIDIEventType.YamahaPara || eve.Type == MIDIEventType.XGPara)
            {
                ((MIDIYamahaParaEvent)eve).YamahaPara_gt = eve.MIDIMessageLst[0][0];
                ((MIDIYamahaParaEvent)eve).YamahaPara_vel = eve.MIDIMessageLst[0][1];
            }
            else if (eve.Type == MIDIEventType.YamahaDevice)
            {
                ((MIDIYamahaDeviceEvent)eve).YamahaDev_gt = eve.MIDIMessageLst[0][0];
                ((MIDIYamahaDeviceEvent)eve).YamahaDev_vel = eve.MIDIMessageLst[0][1];
            }
            else if (eve.Type == MIDIEventType.MIDICh)
            {
                ((MIDIMidiChEvent)eve).ChannelNumber = eve.MIDIMessageLst[0][0];
            }
            else if (eve.Type == MIDIEventType.OutSideProc)
            {
                ((MIDIExtCmdEvent)eve).Kind = eve.MIDIMessageLst[0][0];
                ((MIDIExtCmdEvent)eve).Command = Encoding.GetEncoding(932).GetString(eve.MIDIMessageLst[1]);
            }
            else if (eve.Type == MIDIEventType.KeyScan)
            {
                ((MIDIKeyScanEvent)eve).KeyCode = eve.MIDIMessageLst[0][0];
            }
            else if (eve.Type == MIDIEventType.KeyChange)
            {
                ((MIDIKeyChangeEvent)eve).KeyValue = eve.MIDIMessageLst[0][0];
            }
            else if (eve.Type == MIDIEventType.LoopEnd)
            {
                ((MIDILoopEndEvent)eve).LoopCounter = eve.MIDIMessageLst[0][0] + (eve.MIDIMessageLst[0][1] << 8);
            }
            else if (eve.Type == MIDIEventType.SysExF0)
            {
                ((MIDISysExEvent)eve).Data = new byte[eve.MIDIMessageLst[0].Length - 2];
                Array.Copy(eve.MIDIMessageLst[0], 0, ((MIDISysExEvent)eve).Data, 0, eve.MIDIMessageLst[0].Length - 2);
                ((MIDISysExEvent)eve).GT = eve.MIDIMessageLst[0][eve.MIDIMessageLst[0].Length - 2];
                ((MIDISysExEvent)eve).VEL = eve.MIDIMessageLst[0][eve.MIDIMessageLst[0].Length - 1];
            }
            else if (eve.Type == MIDIEventType.BankProgram || eve.Type == MIDIEventType.BankProgramL)
            {
                ((MIDIBankProgramEvent)eve).ProgramNumber = eve.MIDIMessageLst[0][1];
                ((MIDIBankProgramEvent)eve).ControlChange = eve.MIDIMessageLst[1][2];
            }
            else if (eve.Type == MIDIEventType.MetaTempo)
            {
                ((MIDITempoEvent)eve).TempoValue = -1;
            }
            else if (eve.Type >= MIDIEventType.UserExclusive1 && eve.Type <= MIDIEventType.UserExclusive8)
            {
                ((MIDIUsrExEvent)eve).GT = eve.MIDIMessageLst[0][eve.MIDIMessageLst[0].Length - 2];
                ((MIDIUsrExEvent)eve).VEL = eve.MIDIMessageLst[0][eve.MIDIMessageLst[0].Length - 1];
            }

            return prt.insertEve(TargetEvent, Step, eve);
        }


    }
}
