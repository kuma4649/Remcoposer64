using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Command;
using Remcoposer64.SysExEditorPanel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    public class MdlRolandDeviceEvent : MdlEvent
    {
        public new const string ClipboardStr = "Rol Dev#";
        public override MIDIEventType Type => MIDIEventType.RolandDevice;

        public MdlRolandDeviceEvent(EventManager parent) : base(parent)
        {
        }

        public override int AdjustCursorPosition(int rawPos)
        {
            return rawPos switch
            {
                < 3 => 2,// 3未満なら 2(=ST) にマッピング
                < 4 => 3,// 4未満なら 3(=Exclusive(GT)) にマッピング
                _ => 4// 4以上なら 4(=Velocity) にマッピング
            };
        }

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return cursorInfo.Position switch
            {
                < 3 => ((MIDIRolandDeviceEvent)me).ST.ToString(),
                < 4 => ((MIDIRolandDeviceEvent)me).RolandDev_gt.ToString(),
                < 5 => ((MIDIRolandDeviceEvent)me).RolandDev_vel.ToString(),
                _ => "?"
            };
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIRolandDeviceEvent re = (MIDIRolandDeviceEvent)me;
            return $"{re.Meas + 1},{re.Step + 1}: {ClipboardStr}: {re.ST}, {re.RolandDev_gt}, {re.RolandDev_vel}";
        }
        
        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 3) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[1], out byte gt)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[2], out byte vel)) { WinApi.Beep(); return null; }

            return new MIDIRolandDeviceEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                RolandDev_gt = gt,
                RolandDev_vel = vel
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            var src = (MIDIRolandDeviceEvent)srcMe;
            var other = (MIDIRolandDeviceEvent)otherMe;

            src.RolandDev_gt = other.RolandDev_gt;
            src.RolandDev_vel = other.RolandDev_vel;
        }



        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            me.editing = true;

            keyb.inputState = Keyboard.InputState.EditEvent;
            cursor.Position = AdjustCursorPosition(cursor.Position);
            if (!parent.parent.OverwriteMode) cursor.Position = 2;

            MIDIRolandDeviceEvent re = (MIDIRolandDeviceEvent)me;

            switch (cursor.Position)
            {
                case 2: // ST
                    me.editVal = ST_SPACE;
                    me.virVal = re.ST.ToString().PadLeft(ST_MAXLEN);
                    re.backupST = re.ST;
                    return true;

                case 3: // RolandDev_gt
                    me.editVal = GT_SPACE;
                    me.virVal = re.RolandDev_gt.ToString().PadLeft(GT_MAXLEN);
                    re.backupRolandDev_gt = re.RolandDev_gt;
                    return true;

                case 4: // RolandDev_vel
                    me.editVal = VEL_SPACE;
                    me.virVal = re.RolandDev_vel.ToString().PadLeft(VEL_MAXLEN);
                    re.backupRolandDev_vel = re.RolandDev_vel;
                    return true;
            }

            return false;
        }

        public override bool UpdateActiveEvent(MIDIEvent me, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            if (!me.editing) return true;

            if (keyChar == '\b' && me.editVal.Length > 0)
            {
                me.editVal = "";
                return false;
            }

            switch (cursor.Position)
            {
                case 2: UpdateActive_St((MIDIRolandDeviceEvent)me, keyChar, keyPattern, cursor); break;
                case 3: UpdateActive_RolandDevice_gt((MIDIRolandDeviceEvent)me, keyChar, keyPattern, cursor); break;
                case 4: UpdateActive_RolandDevice_vel((MIDIRolandDeviceEvent)me, keyChar, keyPattern, cursor); break;
            }

            //編集完了したとき挿入モードならカーソルのPositionを0(NoteName)の位置に戻す(本イベントのホームポジションであるSTには戻さない。次のイベント向けに0で初期化する。)
            if (!me.editing)
                if (!parent.parent.OverwriteMode)
                    parent.parent.cursor.Position = 0;

            return !me.editing;
        }


        private void UpdateActive_St(MIDIRolandDeviceEvent re, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(re.editVal, re.virVal, out int newST))
                {
                    WinApi.Beep();
                    return;
                }

                CursorInfo newCursorInfo = new CursorInfo();

                if (keyPattern == CommitKeyPattern.EnterKey)
                {
                    if (parent.parent.OverwriteMode)
                        MoveNext_St2Gt(re, cursor, newCursorInfo, newST, false, MoveNextCursorAction.NextEvent);
                    else
                        MoveNext_St2Gt(re, cursor, newCursorInfo, newST, true, MoveNextCursorAction.NextField);
                }
                else if (keyPattern == CommitKeyPattern.RightKey)
                    MoveNext_St2Gt(re, cursor, newCursorInfo, newST, true, MoveNextCursorAction.NextField);
                else if (keyPattern == CommitKeyPattern.LeftKey)
                    MoveNext_St2Gt(re, cursor, newCursorInfo, newST, true, MoveNextCursorAction.StayOnField);
                else if (keyPattern == CommitKeyPattern.DownKey)
                    MoveNext_St2Gt(re, cursor, newCursorInfo, newST, false, MoveNextCursorAction.NextEvent);
                else if (keyPattern == CommitKeyPattern.UpKey)
                    MoveNext_St2Gt(re, cursor, newCursorInfo, newST, false, MoveNextCursorAction.PreviousEvent);

                return;
            }

            string s = "";
            if (char.IsDigit(keyChar))
            {
                s = (re.editVal.Trim() + keyChar).PadLeft(ST_MAXLEN);
                s = s.Substring(s.Length - ST_MAXLEN, ST_MAXLEN);
            }
            else if (keyChar == 0)
            {
                s = ST_SPACE + re.editVal;
                s = s.Substring(s.Length - ST_MAXLEN - 1, ST_MAXLEN);
            }

            if (int.TryParse(s, out ni) && ni.IsBetween(ST_MINVALUE, ST_MAXVALUE))
                re.editVal = s;
            else if (s.IsEmptyOrWhite())
                re.editVal = s;
            else
                WinApi.Beep();

            if (re.editVal.Trim().Length == ST_MAXLEN)
            {
                CursorInfo newCursorInfo = new CursorInfo();
                int ev = int.Parse(re.editVal);

                if (parent.parent.OverwriteMode)
                    MoveNext_St2Gt(re, cursor, newCursorInfo, ev, false, MoveNextCursorAction.NextEvent);
                else
                    MoveNext_St2Gt(re, cursor, newCursorInfo, ev, true, MoveNextCursorAction.NextField);
            }
        }

        private void MoveNext_St2Gt(
            MIDIRolandDeviceEvent re,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            int newST,
            bool newEditing,
            MoveNextCursorAction action)
        {
            try
            {
                ApplyCursorMove(
                    re,
                    cursorInfo,
                    newCursorInfo,
                    action,
                    1,
                    GT_SPACE,
                    re.RolandDev_gt.ToString()
                );

                int oldST = re.ST;
                re.ST = newST;

                if (!newEditing) commit(re);

                ApplyUndoRedo(
                    cursorInfo,
                    oldST,
                    true,
                    newCursorInfo,
                    newST,
                    newEditing
                );
            }
            catch
            {
                WinApi.Beep();
                return;
            }
        }


        private void UpdateActive_RolandDevice_gt(MIDIRolandDeviceEvent re, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;
            CursorInfo newCursorInfo = null;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(re.editVal, re.virVal, out ni)
                    || !ni.IsBetween(MIDIRolandDeviceEvent.GtMin, MIDIRolandDeviceEvent.GtMax))
                {
                    WinApi.Beep();
                    return;
                }

                newCursorInfo = new CursorInfo();

                if (keyPattern == CommitKeyPattern.EnterKey)
                {
                    if (parent.parent.OverwriteMode)
                        MoveNext_Gt2Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                    else
                        MoveNext_Gt2Vel(re, cursor, newCursorInfo, ni, true, MoveNextCursorAction.NextField);
                }
                else if (keyPattern == CommitKeyPattern.RightKey)
                    MoveNext_Gt2Vel(re, cursor, newCursorInfo, ni, true, MoveNextCursorAction.NextField);
                else if (keyPattern == CommitKeyPattern.LeftKey)
                    MoveNext_Gt2Vel(re, cursor, newCursorInfo, ni, true, MoveNextCursorAction.StayOnField);
                else if (keyPattern == CommitKeyPattern.DownKey)
                    MoveNext_Gt2Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                else if (keyPattern == CommitKeyPattern.UpKey)
                    MoveNext_Gt2Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.PreviousEvent);

                return;
            }

            string s = "";
            if (char.IsDigit(keyChar))
            {
                s = (re.editVal.Trim() + keyChar).PadLeft(GT_MAXLEN);
                s = s.Substring(s.Length - GT_MAXLEN, GT_MAXLEN);
            }
            else if (keyChar == 0)
            {
                s = GT_SPACE + re.editVal;
                s = s.Substring(s.Length - GT_MAXLEN - 1, GT_MAXLEN);
            }

            if (int.TryParse(s, out ni) && ni.IsBetween(MIDIRolandDeviceEvent.GtMin, MIDIRolandDeviceEvent.GtMax))
                re.editVal = s;
            else if (s.IsEmptyOrWhite())
                re.editVal = s;
            else
                WinApi.Beep();

            if (re.editVal.Trim().Length == GT_MAXLEN)
            {
                if (!int.TryParse(re.editVal, out ni)) return;

                newCursorInfo = new CursorInfo();
                MoveNext_Gt2Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextField);
            }
        }

        private void MoveNext_Gt2Vel(
            MIDIRolandDeviceEvent re,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            int newGt,
            bool newEditing,
            MoveNextCursorAction action)
        {
            try
            {
                ApplyCursorMove(
                    re,
                    cursorInfo,
                    newCursorInfo,
                    action,
                    1,
                    VEL_SPACE,
                    re.RolandDev_vel.ToString()
                );

                int oldGt = re.RolandDev_gt;
                re.RolandDev_gt = (byte)newGt;

                if (!newEditing) commit(re);

                ApplyUndoRedo(
                    cursorInfo,
                    oldGt,
                    true,
                    newCursorInfo,
                    newGt,
                    newEditing
                );
            }
            catch
            {
                WinApi.Beep();
                return;
            }
        }


        private void UpdateActive_RolandDevice_vel(MIDIRolandDeviceEvent re, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;
            CursorInfo newCursorInfo = null;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(re.editVal, re.virVal, out ni)
                    || !ni.IsBetween(MIDIRolandDeviceEvent.VelMin, MIDIRolandDeviceEvent.VelMax))
                {
                    WinApi.Beep();
                    return;
                }

                newCursorInfo = new CursorInfo();

                if (keyPattern == CommitKeyPattern.EnterKey)
                {
                    if (parent.parent.OverwriteMode)
                        MoveNext_Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                    else
                        MoveNext_Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                }
                else if (keyPattern == CommitKeyPattern.RightKey)
                {
                    if (parent.parent.OverwriteMode)
                        MoveNext_Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                    else
                        MoveNext_Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                }
                else if (keyPattern == CommitKeyPattern.LeftKey)
                    MoveNext_Vel(re, cursor, newCursorInfo, ni, true, MoveNextCursorAction.StayOnField);
                else if (keyPattern == CommitKeyPattern.DownKey)
                    MoveNext_Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                else if (keyPattern == CommitKeyPattern.UpKey)
                    MoveNext_Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.PreviousEvent);

                return;
            }

            string s = "";
            if (char.IsDigit(keyChar))
            {
                s = (re.editVal.Trim() + keyChar).PadLeft(VEL_MAXLEN);
                s = s.Substring(s.Length - VEL_MAXLEN, VEL_MAXLEN);
            }
            else if (keyChar == 0)
            {
                s = VEL_SPACE + re.editVal;
                s = s.Substring(s.Length - VEL_MAXLEN - 1, VEL_MAXLEN);
            }

            if (int.TryParse(s, out ni) && ni.IsBetween(MIDIRolandDeviceEvent.VelMin, MIDIRolandDeviceEvent.VelMax))
                re.editVal = s;
            else if (s.IsEmptyOrWhite())
                re.editVal = s;
            else
                WinApi.Beep();

            if (re.editVal.Trim().Length == VEL_MAXLEN)
            {
                if (!int.TryParse(re.editVal, out ni)) return;

                newCursorInfo = new CursorInfo();
                if (parent.parent.OverwriteMode)
                    MoveNext_Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                else
                    MoveNext_Vel(re, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextField);
            }
        }

        private void MoveNext_Vel(
            MIDIRolandDeviceEvent re,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            int newVelocity,
            bool newEditing,
            MoveNextCursorAction action)
        {
            try
            {
                ApplyCursorMove(re, cursorInfo, newCursorInfo, action, 0, "", "");

                int oldVelocity = re.RolandDev_vel;
                re.RolandDev_vel = (byte)newVelocity;

                if (!newEditing) commit(re);

                ApplyUndoRedo(
                    cursorInfo,
                    oldVelocity,
                    true,
                    newCursorInfo,
                    newVelocity,
                    newEditing
                );
            }
            catch
            {
                WinApi.Beep();
                return;
            }
        }


        private void ApplyCursorMove(
            MIDIRolandDeviceEvent re,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            MoveNextCursorAction action,
            int nextFieldOffset,
            string nextEditVal,
            string nextVirVal)
        {
            switch (action)
            {
                case MoveNextCursorAction.NextEvent:
                    newCursorInfo.Index = cursorInfo.Index + 1;
                    newCursorInfo.EventNode = cursorInfo.EventNode.Next;
                    newCursorInfo.Position = cursorInfo.Position;
                    break;

                case MoveNextCursorAction.PreviousEvent:
                    newCursorInfo.Index = cursorInfo.Index - 1;
                    newCursorInfo.EventNode = cursorInfo.EventNode.Previous;
                    newCursorInfo.Position = cursorInfo.Position;
                    break;

                case MoveNextCursorAction.NextField:
                    newCursorInfo.Index = cursorInfo.Index;
                    newCursorInfo.EventNode = cursorInfo.EventNode;
                    newCursorInfo.Position = cursorInfo.Position + nextFieldOffset;
                    break;

                case MoveNextCursorAction.StayOnField:
                    newCursorInfo.Index = cursorInfo.Index;
                    newCursorInfo.EventNode = cursorInfo.EventNode;
                    newCursorInfo.Position = cursorInfo.Position;
                    break;
            }

            ApplyEditValAndVirVal(re, action, nextEditVal, nextVirVal);
        }

        private void ApplyEditValAndVirVal(
            MIDIRolandDeviceEvent re,
            MoveNextCursorAction action,
            string nextEditVal,
            string nextVirVal)
        {
            switch (action)
            {
                case MoveNextCursorAction.NextEvent:
                case MoveNextCursorAction.PreviousEvent:
                    re.editVal = "";
                    re.virVal = "";
                    break;

                case MoveNextCursorAction.NextField:
                    re.editVal = nextEditVal;
                    re.virVal = nextVirVal;
                    break;

                case MoveNextCursorAction.StayOnField:
                    // 何もしない
                    break;
            }
        }

        private void ApplyUndoRedo(
            // --- old block ---
            CursorInfo oldCursor,
            object oldVal,
            bool oldEditing,
            // --- new block ---
            CursorInfo newCursor,
            object newVal,
            bool newEditing)
        {
            var cmd = new EditRolandDeviceCommand(
                parent,
                parent.parent,
                oldCursor.Index,
                // --- old block ---
                oldVal,
                oldCursor.Index,
                oldCursor.Position,
                oldEditing,
                // --- new block ---
                newVal,
                newCursor.Index,
                newCursor.Position,
                newEditing
            );

            ExecuteUndoRedoCommand(cmd);
        }


        private void commit(MIDIRolandDeviceEvent pe)
        {
            pe.editing = false;

            MIDIRolandDeviceEvent.oST = pe.ST;
            MIDIRolandDeviceEvent.oRolandDev_gt = pe.RolandDev_gt;
            MIDIRolandDeviceEvent.oRolandDev_vel = pe.RolandDev_vel;
        }

        public override void Commit(MIDIEvent me, CursorInfo cursorInfo, CommitKeyPattern keyPattern)
        {
            if (!me.editing) return;

            MIDIRolandDeviceEvent re = (MIDIRolandDeviceEvent)me;
            if (keyPattern == CommitKeyPattern.OtherKey)
            {
                CursorInfo newCursorInfo = new CursorInfo();
                // 入力値があればそれを使い、なければ元の値を使う
                if (!Common.TryParseEither(re.editVal, re.virVal, out int ni))
                {
                    WinApi.Beep();
                    return;
                }

                switch (cursorInfo.Position)
                {
                    case 2:
                        if (!ni.IsBetween(ST_MINVALUE, ST_MAXVALUE))
                        {
                            WinApi.Beep();
                            return;
                        }
                        MoveNext_St2Gt(re, cursorInfo, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                        break;

                    case 3:
                        if (!ni.IsBetween(MIDIRolandDeviceEvent.GtMin, MIDIRolandDeviceEvent.GtMax))
                        {
                            WinApi.Beep();
                            return;
                        }
                        MoveNext_Gt2Vel(re, cursorInfo, newCursorInfo, ni, false, MoveNextCursorAction.NextField);
                        break;

                    case 4:
                        if (!ni.IsBetween(MIDIRolandDeviceEvent.VelMin, MIDIRolandDeviceEvent.VelMax))
                        {
                            WinApi.Beep();
                            return;
                        }

                        MoveNext_Vel(re, cursorInfo, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                        break;
                }

                return;
            }

            // Enter / Arrow keys の場合は UpdateActiveXXX('\r') を呼ぶ
            switch (cursorInfo.Position)
            {
                case 2:
                    UpdateActive_St(re, '\r', keyPattern, cursorInfo);
                    break;

                case 3:
                    UpdateActive_RolandDevice_gt(re, '\r', keyPattern, cursorInfo);
                    break;

                case 4:
                    UpdateActive_RolandDevice_vel(re, '\r', keyPattern, cursorInfo);
                    break;
            }

        }



    }
}
