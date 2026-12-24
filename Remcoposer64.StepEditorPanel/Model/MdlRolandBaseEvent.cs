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
    public class MdlRolandBaseEvent : MdlEvent
    {
        public new const string ClipboardStr = "Rol Base";
        public override MIDIEventType Type => MIDIEventType.RolandBase;

        public MdlRolandBaseEvent(EventManager parent) : base(parent)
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
                < 3 => ((MIDIRolandBaseEvent)me).ST.ToString(),
                < 4 => ((MIDIRolandBaseEvent)me).RolandBase_gt.ToString(),
                < 5 => ((MIDIRolandBaseEvent)me).RolandBase_vel.ToString(),
                _ => "?"
            };
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIRolandBaseEvent re = (MIDIRolandBaseEvent)me;
            return $"{re.Meas + 1},{re.Step + 1}: {ClipboardStr}: {re.ST}, {re.RolandBase_gt}, {re.RolandBase_vel}";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 3) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[1], out byte gt)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[2], out byte vel)) { WinApi.Beep(); return null; }

            return new MIDIRolandBaseEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                RolandBase_gt = gt,
                RolandBase_vel = vel
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            var src = (MIDIRolandBaseEvent)srcMe;
            var other = (MIDIRolandBaseEvent)otherMe;

            src.RolandBase_gt = other.RolandBase_gt;
            src.RolandBase_vel = other.RolandBase_vel;
        }



        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            me.editing = true;

            keyb.inputState = Keyboard.InputState.EditEvent;
            cursor.Position = AdjustCursorPosition(cursor.Position);
            if (!parent.parent.OverwriteMode) cursor.Position = 2;
            
            MIDIRolandBaseEvent re = (MIDIRolandBaseEvent)me;
            switch (cursor.Position)
            {
                case 2: // ST
                    me.editVal = ST_SPACE;
                    me.virVal = re.ST.ToString().PadLeft(ST_MAXLEN);
                    re.backupST = re.ST;
                    return true;
                case 3: // RolandBase_gt
                    me.editVal = GT_SPACE;
                    me.virVal = re.RolandBase_gt.ToString().PadLeft(GT_MAXLEN);
                    re.backupRolandBase_gt = re.RolandBase_gt;
                    return true;
                case 4: // RolandBase_vel
                    me.editVal = VEL_SPACE;
                    me.virVal = re.RolandBase_vel.ToString().PadLeft(VEL_MAXLEN);
                    re.backupRolandBase_vel = re.RolandBase_vel;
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
                case 2: UpdateActive_St((MIDIRolandBaseEvent)me, keyChar, keyPattern, cursor); break;
                case 3: UpdateActive_RolandBase_gt((MIDIRolandBaseEvent)me, keyChar, keyPattern, cursor); break;
                case 4: UpdateActive_RolandBase_vel((MIDIRolandBaseEvent)me, keyChar, keyPattern, cursor); break;
            }

            //編集完了したとき挿入モードならカーソルのPositionを0(NoteName)の位置に戻す(本イベントのホームポジションであるSTには戻さない。次のイベント向けに0で初期化する。)
            if (!me.editing)
                if (!parent.parent.OverwriteMode)
                    parent.parent.cursor.Position = 0;

            return !me.editing;
        }


        private void UpdateActive_St(MIDIRolandBaseEvent re, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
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
            MIDIRolandBaseEvent re,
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
                    re.RolandBase_gt.ToString()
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


        private void UpdateActive_RolandBase_gt(MIDIRolandBaseEvent re, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;
            CursorInfo newCursorInfo = null;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(re.editVal, re.virVal, out ni) 
                    || !ni.IsBetween(MIDIRolandBaseEvent.GtMin, MIDIRolandBaseEvent.GtMax))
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

            if (int.TryParse(s, out ni) && ni.IsBetween(MIDIRolandBaseEvent.GtMin, MIDIRolandBaseEvent.GtMax))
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
            MIDIRolandBaseEvent re,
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
                    re.RolandBase_vel.ToString()
                );

                int oldGt = re.RolandBase_gt;
                re.RolandBase_gt = (byte)newGt;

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


        private void UpdateActive_RolandBase_vel(MIDIRolandBaseEvent re, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;
            CursorInfo newCursorInfo = null;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(re.editVal, re.virVal, out ni) || !ni.IsBetween(MIDIRolandBaseEvent.VelMin, MIDIRolandBaseEvent.VelMax))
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

            if (int.TryParse(s, out ni) && ni.IsBetween(MIDIRolandBaseEvent.VelMin, MIDIRolandBaseEvent.VelMax))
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
            MIDIRolandBaseEvent re,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            int newVelocity,
            bool newEditing,
            MoveNextCursorAction action)
        {
            try
            {
                ApplyCursorMove(re, cursorInfo, newCursorInfo, action, 0, "", "");

                int oldVelocity = re.RolandBase_vel;
                re.RolandBase_vel = (byte)newVelocity;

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
            MIDIRolandBaseEvent re,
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
            MIDIRolandBaseEvent re,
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
            var cmd = new EditRolandBaseCommand(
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

        private void commit(MIDIRolandBaseEvent pe)
        {
            pe.editing = false;

            MIDIRolandBaseEvent.oST = pe.ST;
            MIDIRolandBaseEvent.oRolandBase_gt = pe.RolandBase_gt;
            MIDIRolandBaseEvent.oRolandBase_vel = pe.RolandBase_vel;
        }

        public override void Commit(MIDIEvent me, CursorInfo cursorInfo, CommitKeyPattern keyPattern)
        {
            if (!me.editing) return;

            MIDIRolandBaseEvent re = (MIDIRolandBaseEvent)me;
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
                        if (!ni.IsBetween(MIDIRolandBaseEvent.GtMin, MIDIRolandBaseEvent.GtMax))
                        {
                            WinApi.Beep();
                            return;
                        }
                        MoveNext_Gt2Vel(re, cursorInfo, newCursorInfo, ni, false, MoveNextCursorAction.NextField);
                        break;

                    case 4:
                        if (!ni.IsBetween(MIDIRolandBaseEvent.VelMin, MIDIRolandBaseEvent.VelMax))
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
                    UpdateActive_RolandBase_gt(re, '\r', keyPattern, cursorInfo);
                    break;

                case 4:
                    UpdateActive_RolandBase_vel(re, '\r', keyPattern, cursorInfo);
                    break;
            }

        }

    }
}
