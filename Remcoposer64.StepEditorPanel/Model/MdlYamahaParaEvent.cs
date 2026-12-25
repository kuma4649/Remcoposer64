using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Command;
using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    public class MdlYamahaParaEvent : MdlEvent
    {
        public new const string ClipboardStr = "Yam Para";
        public override MIDIEventType Type => MIDIEventType.YamahaPara;

        public MdlYamahaParaEvent(EventManager parent) : base(parent)
        {
        }

        public override int AdjustCursorPosition(int rawPos)
        {
            return rawPos switch
            {
                < 3 => 2,// ST
                < 4 => 3,// GT
                _ => 4// Velocity
            };
        }

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return cursorInfo.Position switch
            {
                < 3 => ((MIDIYamahaParaEvent)me).ST.ToString(),
                < 4 => ((MIDIYamahaParaEvent)me).YamahaPara_gt.ToString(),
                < 5 => ((MIDIYamahaParaEvent)me).YamahaPara_vel.ToString(),
                _ => "?"
            };
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIYamahaParaEvent ye = (MIDIYamahaParaEvent)me;
            return $"{ye.Meas + 1},{ye.Step + 1}: {ClipboardStr}: {ye.ST}, {ye.YamahaPara_gt}, {ye.YamahaPara_vel}";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 3) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[1], out byte gt)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[2], out byte vel)) { WinApi.Beep(); return null; }

            return new MIDIYamahaParaEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                YamahaPara_gt = gt,
                YamahaPara_vel = vel
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            var src = (MIDIYamahaParaEvent)srcMe;
            var other = (MIDIYamahaParaEvent)otherMe;

            src.YamahaPara_gt = other.YamahaPara_gt;
            src.YamahaPara_vel = other.YamahaPara_vel;
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            me.editing = true;

            keyb.inputState = Keyboard.InputState.EditEvent;
            cursor.Position = AdjustCursorPosition(cursor.Position);
            if (!parent.parent.OverwriteMode) cursor.Position = 2;

            MIDIYamahaParaEvent ye = (MIDIYamahaParaEvent)me;
            switch (cursor.Position)
            {
                case 2: // ST
                    me.editVal = ST_SPACE;
                    me.virVal = ye.ST.ToString().PadLeft(ST_MAXLEN);
                    ye.backupST = ye.ST;
                    return true;
                case 3: // GT
                    me.editVal = GT_SPACE;
                    me.virVal = ye.YamahaPara_gt.ToString().PadLeft(GT_MAXLEN);
                    ye.backupYamahaPara_gt = ye.YamahaPara_gt;
                    return true;
                case 4: // Velocity
                    me.editVal = VEL_SPACE;
                    me.virVal = ye.YamahaPara_vel.ToString().PadLeft(VEL_MAXLEN);
                    ye.backupYamahaPara_vel = ye.YamahaPara_vel;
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
                case 2: UpdateActive_St((MIDIYamahaParaEvent)me, keyChar, keyPattern, cursor); break;
                case 3: UpdateActive_Gt((MIDIYamahaParaEvent)me, keyChar, keyPattern, cursor); break;
                case 4: UpdateActive_Vel((MIDIYamahaParaEvent)me, keyChar, keyPattern, cursor); break;
            }

            //編集完了したとき挿入モードならカーソルのPositionを0(NoteName)の位置に戻す
            if (!me.editing)
                if (!parent.parent.OverwriteMode)
                    parent.parent.cursor.Position = 0;

            return !me.editing;
        }

        private void UpdateActive_St(MIDIYamahaParaEvent ye, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(ye.editVal, ye.virVal, out int newST))
                {
                    WinApi.Beep();
                    return;
                }

                CursorInfo newCursorInfo = new CursorInfo();

                if (keyPattern == CommitKeyPattern.EnterKey)
                {
                    if (parent.parent.OverwriteMode)
                        MoveNext_St2Gt(ye, cursor, newCursorInfo, newST, false, MoveNextCursorAction.NextEvent);
                    else
                        MoveNext_St2Gt(ye, cursor, newCursorInfo, newST, true, MoveNextCursorAction.NextField);
                }
                else if (keyPattern == CommitKeyPattern.RightKey)
                    MoveNext_St2Gt(ye, cursor, newCursorInfo, newST, true, MoveNextCursorAction.NextField);
                else if (keyPattern == CommitKeyPattern.LeftKey)
                    MoveNext_St2Gt(ye, cursor, newCursorInfo, newST, true, MoveNextCursorAction.StayOnField);
                else if (keyPattern == CommitKeyPattern.DownKey)
                    MoveNext_St2Gt(ye, cursor, newCursorInfo, newST, false, MoveNextCursorAction.NextEvent);
                else if (keyPattern == CommitKeyPattern.UpKey)
                    MoveNext_St2Gt(ye, cursor, newCursorInfo, newST, false, MoveNextCursorAction.PreviousEvent);

                return;
            }

            string s = "";
            if (char.IsDigit(keyChar))
            {
                s = (ye.editVal.Trim() + keyChar).PadLeft(ST_MAXLEN);
                s = s.Substring(s.Length - ST_MAXLEN, ST_MAXLEN);
            }
            else if (keyChar == 0)
            {
                s = ST_SPACE + ye.editVal;
                s = s.Substring(s.Length - ST_MAXLEN - 1, ST_MAXLEN);
            }

            if (int.TryParse(s, out ni) && ni.IsBetween(ST_MINVALUE, ST_MAXVALUE))
                ye.editVal = s;
            else if (s.IsEmptyOrWhite())
                ye.editVal = s;
            else
                WinApi.Beep();

            if (ye.editVal.Trim().Length == ST_MAXLEN)
            {
                CursorInfo newCursorInfo = new CursorInfo();
                int ev = int.Parse(ye.editVal);

                if (parent.parent.OverwriteMode)
                    MoveNext_St2Gt(ye, cursor, newCursorInfo, ev, false, MoveNextCursorAction.NextEvent);
                else
                    MoveNext_St2Gt(ye, cursor, newCursorInfo, ev, true, MoveNextCursorAction.NextField);
            }
        }

        private void MoveNext_St2Gt(
            MIDIYamahaParaEvent ye,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            int newST,
            bool newEditing,
            MoveNextCursorAction action)
        {
            try
            {
                ApplyCursorMove(ye, cursorInfo, newCursorInfo, action, 1, GT_SPACE, ye.YamahaPara_gt.ToString());

                int oldST = ye.ST;
                ye.ST = newST;

                if (!newEditing) commit(ye);

                ApplyUndoRedo(cursorInfo, oldST, true, newCursorInfo, newST, newEditing);
            }
            catch
            {
                WinApi.Beep();
            }
        }

        private void UpdateActive_Gt(MIDIYamahaParaEvent ye, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;
            CursorInfo newCursorInfo;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(ye.editVal, ye.virVal, out ni)
                    || !ni.IsBetween(MIDIYamahaParaEvent.GtMin, MIDIYamahaParaEvent.GtMax))
                {
                    WinApi.Beep();
                    return;
                }

                newCursorInfo = new CursorInfo();

                if (keyPattern == CommitKeyPattern.EnterKey)
                {
                    if (parent.parent.OverwriteMode)
                        MoveNext_Gt2Vel(ye, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                    else
                        MoveNext_Gt2Vel(ye, cursor, newCursorInfo, ni, true, MoveNextCursorAction.NextField);
                }
                else if (keyPattern == CommitKeyPattern.RightKey)
                    MoveNext_Gt2Vel(ye, cursor, newCursorInfo, ni, true, MoveNextCursorAction.NextField);
                else if (keyPattern == CommitKeyPattern.LeftKey)
                    MoveNext_Gt2Vel(ye, cursor, newCursorInfo, ni, true, MoveNextCursorAction.StayOnField);
                else if (keyPattern == CommitKeyPattern.DownKey)
                    MoveNext_Gt2Vel(ye, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                else if (keyPattern == CommitKeyPattern.UpKey)
                    MoveNext_Gt2Vel(ye, cursor, newCursorInfo, ni, false, MoveNextCursorAction.PreviousEvent);

                return;
            }

            string s = "";
            if (char.IsDigit(keyChar))
            {
                s = (ye.editVal.Trim() + keyChar).PadLeft(GT_MAXLEN);
                s = s.Substring(s.Length - GT_MAXLEN, GT_MAXLEN);
            }
            else if (keyChar == 0)
            {
                s = GT_SPACE + ye.editVal;
                s = s.Substring(s.Length - GT_MAXLEN - 1, GT_MAXLEN);
            }

            if (int.TryParse(s, out ni) && ni.IsBetween(MIDIYamahaParaEvent.GtMin, MIDIYamahaParaEvent.GtMax))
                ye.editVal = s;
            else if (s.IsEmptyOrWhite())
                ye.editVal = s;
            else
                WinApi.Beep();

            if (ye.editVal.Trim().Length == GT_MAXLEN)
            {
                if (!int.TryParse(ye.editVal, out ni)) return;

                newCursorInfo = new CursorInfo();
                MoveNext_Gt2Vel(ye, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextField);
            }
        }

        private void MoveNext_Gt2Vel(
            MIDIYamahaParaEvent ye,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            int newGt,
            bool newEditing,
            MoveNextCursorAction action)
        {
            try
            {
                ApplyCursorMove(ye, cursorInfo, newCursorInfo, action, 1, VEL_SPACE, ye.YamahaPara_vel.ToString());

                int oldGt = ye.YamahaPara_gt;
                ye.YamahaPara_gt = (byte)newGt;

                if (!newEditing) commit(ye);

                ApplyUndoRedo(cursorInfo, oldGt, true, newCursorInfo, newGt, newEditing);
            }
            catch
            {
                WinApi.Beep();
            }
        }

        private void UpdateActive_Vel(MIDIYamahaParaEvent ye, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;
            CursorInfo newCursorInfo;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(ye.editVal, ye.virVal, out ni)
                    || !ni.IsBetween(MIDIYamahaParaEvent.VelMin, MIDIYamahaParaEvent.VelMax))
                {
                    WinApi.Beep();
                    return;
                }

                newCursorInfo = new CursorInfo();

                if (keyPattern == CommitKeyPattern.LeftKey)
                    MoveNext_Vel(ye, cursor, newCursorInfo, ni, true, MoveNextCursorAction.StayOnField);
                else if (keyPattern == CommitKeyPattern.UpKey)
                    MoveNext_Vel(ye, cursor, newCursorInfo, ni, false, MoveNextCursorAction.PreviousEvent);
                else
                    MoveNext_Vel(ye, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);

                return;
            }

            string s = "";
            if (char.IsDigit(keyChar))
            {
                s = (ye.editVal.Trim() + keyChar).PadLeft(VEL_MAXLEN);
                s = s.Substring(s.Length - VEL_MAXLEN, VEL_MAXLEN);
            }
            else if (keyChar == 0)
            {
                s = VEL_SPACE + ye.editVal;
                s = s.Substring(s.Length - VEL_MAXLEN - 1, VEL_MAXLEN);
            }

            if (int.TryParse(s, out ni) && ni.IsBetween(MIDIYamahaParaEvent.VelMin, MIDIYamahaParaEvent.VelMax))
                ye.editVal = s;
            else if (s.IsEmptyOrWhite())
                ye.editVal = s;
            else
                WinApi.Beep();

            if (ye.editVal.Trim().Length == VEL_MAXLEN)
            {
                if (!int.TryParse(ye.editVal, out ni)) return;

                newCursorInfo = new CursorInfo();
                if (parent.parent.OverwriteMode)
                    MoveNext_Vel(ye, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                else
                    MoveNext_Vel(ye, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextField);
            }
        }

        private void MoveNext_Vel(
            MIDIYamahaParaEvent ye,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            int newVelocity,
            bool newEditing,
            MoveNextCursorAction action)
        {
            try
            {
                ApplyCursorMove(ye, cursorInfo, newCursorInfo, action, 0, "", "");

                int oldVelocity = ye.YamahaPara_vel;
                ye.YamahaPara_vel = (byte)newVelocity;

                if (!newEditing) commit(ye);

                ApplyUndoRedo(cursorInfo, oldVelocity, true, newCursorInfo, newVelocity, newEditing);
            }
            catch
            {
                WinApi.Beep();
            }
        }

        private void ApplyCursorMove(
            MIDIYamahaParaEvent ye,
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
                    ye.editVal = "";
                    ye.virVal = "";
                    break;

                case MoveNextCursorAction.PreviousEvent:
                    newCursorInfo.Index = cursorInfo.Index - 1;
                    newCursorInfo.EventNode = cursorInfo.EventNode.Previous;
                    newCursorInfo.Position = cursorInfo.Position;
                    ye.editVal = "";
                    ye.virVal = "";
                    break;

                case MoveNextCursorAction.NextField:
                    newCursorInfo.Index = cursorInfo.Index;
                    newCursorInfo.EventNode = cursorInfo.EventNode;
                    newCursorInfo.Position = cursorInfo.Position + nextFieldOffset;
                    ye.editVal = nextEditVal;
                    ye.virVal = nextVirVal;
                    break;

                case MoveNextCursorAction.StayOnField:
                    newCursorInfo.Index = cursorInfo.Index;
                    newCursorInfo.EventNode = cursorInfo.EventNode;
                    newCursorInfo.Position = cursorInfo.Position;
                    break;
            }
        }

        private void ApplyUndoRedo(
            CursorInfo oldCursor,
            object oldVal,
            bool oldEditing,
            CursorInfo newCursor,
            object newVal,
            bool newEditing)
        {
            var cmd = new EditYamahaParaCommand(
                parent,
                parent.parent,
                oldCursor.Index,
                oldVal,
                oldCursor.Index,
                oldCursor.Position,
                oldEditing,
                newVal,
                newCursor.Index,
                newCursor.Position,
                newEditing
            );

            ExecuteUndoRedoCommand(cmd);
        }

        private void commit(MIDIYamahaParaEvent ye)
        {
            ye.editing = false;

            MIDIYamahaParaEvent.oST = ye.ST;
            MIDIYamahaParaEvent.oYamahaPara_gt = ye.YamahaPara_gt;
            MIDIYamahaParaEvent.oYamahaPara_vel = ye.YamahaPara_vel;
        }

        public override void Commit(MIDIEvent me, CursorInfo cursorInfo, CommitKeyPattern keyPattern)
        {
            if (!me.editing) return;

            MIDIYamahaParaEvent ye = (MIDIYamahaParaEvent)me;
            if (keyPattern == CommitKeyPattern.OtherKey)
            {
                CursorInfo newCursorInfo = new CursorInfo();
                // 入力値があればそれを使い、なければ元の値を使う
                if (!Common.TryParseEither(ye.editVal, ye.virVal, out int ni))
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
                        MoveNext_St2Gt(ye, cursorInfo, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                        break;

                    case 3:
                        if (!ni.IsBetween(MIDIYamahaParaEvent.GtMin, MIDIYamahaParaEvent.GtMax))
                        {
                            WinApi.Beep();
                            return;
                        }
                        MoveNext_Gt2Vel(ye, cursorInfo, newCursorInfo, ni, false, MoveNextCursorAction.NextField);
                        break;

                    case 4:
                        if (!ni.IsBetween(MIDIYamahaParaEvent.VelMin, MIDIYamahaParaEvent.VelMax))
                        {
                            WinApi.Beep();
                            return;
                        }
                        MoveNext_Vel(ye, cursorInfo, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                        break;
                }

                return;
            }

            // Enter / Arrow keys の場合は UpdateActiveXXX('\r') を呼ぶ
            switch (cursorInfo.Position)
            {
                case 2:
                    UpdateActive_St(ye, '\r', keyPattern, cursorInfo);
                    break;

                case 3:
                    UpdateActive_Gt(ye, '\r', keyPattern, cursorInfo);
                    break;

                case 4:
                    UpdateActive_Vel(ye, '\r', keyPattern, cursorInfo);
                    break;
            }
        }
    }
}
