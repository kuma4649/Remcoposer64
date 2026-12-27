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
    public class MdlBankProgramEvent : MdlEvent
    {
        public new const string ClipboardStr = "Bank Pg.";

        public override MIDIEventType Type => MIDIEventType.BankProgram;

        public MdlBankProgramEvent(EventManager parent) : base(parent)
        {
        }

        public override int AdjustCursorPosition(int rawPos)
        {
            return rawPos switch
            {
                < 3 => 2,// 3未満なら 2(=ST) にマッピング
                < 4 => 3,// 4未満なら 3(=ControlChange(GT)) にマッピング
                _ => 4// 4以上なら 4(=ProgramNumber) にマッピング
            };
        }

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return cursorInfo.Position switch
            {
                < 3 => ((MIDIBankProgramEvent)me).ST.ToString(),
                < 4 => ((MIDIBankProgramEvent)me).ControlChange.ToString(),
                < 5 => ((MIDIBankProgramEvent)me).ProgramNumber.ToString(),
                _ => "?"
            };
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIBankProgramEvent re = (MIDIBankProgramEvent)me;
            return $"{re.Meas + 1},{re.Step + 1}: {ClipboardStr}: {re.ST}, {re.ControlChange}, {re.ProgramNumber}";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 3) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[1], out byte gt)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[2], out byte vel)) { WinApi.Beep(); return null; }

            return new MIDIBankProgramEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                ControlChange = gt,
                ProgramNumber = vel
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            var src = (MIDIBankProgramEvent)srcMe;
            var other = (MIDIBankProgramEvent)otherMe;

            src.ControlChange = other.ControlChange;
            src.ProgramNumber = other.ProgramNumber;
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            me.editing = true;

            keyb.inputState = Keyboard.InputState.EditEvent;
            cursor.Position = AdjustCursorPosition(cursor.Position);
            if (!parent.parent.OverwriteMode) cursor.Position = 2;

            MIDIBankProgramEvent bp = (MIDIBankProgramEvent)me;

            switch (cursor.Position)
            {
                case 2: // ST
                    me.editVal = ST_SPACE;
                    me.virVal = bp.ST.ToString().PadLeft(ST_MAXLEN);
                    bp.backupST = bp.ST;
                    return true;

                case 3: // ControlChange
                    me.editVal = GT_SPACE;
                    me.virVal = bp.ControlChange.ToString().PadLeft(GT_MAXLEN);
                    bp.backupControlChange = bp.ControlChange;
                    return true;

                case 4: // RolandPara_vel
                    me.editVal = VEL_SPACE;
                    me.virVal = bp.ProgramNumber.ToString().PadLeft(VEL_MAXLEN);
                    bp.backupProgramNumber = bp.ProgramNumber;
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
                case 2: UpdateActive_St((MIDIBankProgramEvent)me, keyChar, keyPattern, cursor); break;
                case 3: UpdateActive_ControlChange((MIDIBankProgramEvent)me, keyChar, keyPattern, cursor); break;
                case 4: UpdateActive_ProgramNumber((MIDIBankProgramEvent)me, keyChar, keyPattern, cursor); break;
            }

            //編集完了したとき挿入モードならカーソルのPositionを0(NoteName)の位置に戻す(本イベントのホームポジションであるSTには戻さない。次のイベント向けに0で初期化する。)
            if (!me.editing)
                if (!parent.parent.OverwriteMode)
                    parent.parent.cursor.Position = 0;

            return !me.editing;
        }


        private void UpdateActive_St(MIDIBankProgramEvent bp, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(bp.editVal, bp.virVal, out int newST))
                {
                    WinApi.Beep();
                    return;
                }

                CursorInfo newCursorInfo = new CursorInfo();

                if (keyPattern == CommitKeyPattern.EnterKey)
                {
                    if (parent.parent.OverwriteMode)
                        MoveNext_St2Gt(bp, cursor, newCursorInfo, newST, false, MoveNextCursorAction.NextEvent);
                    else
                        MoveNext_St2Gt(bp, cursor, newCursorInfo, newST, true, MoveNextCursorAction.NextField);
                }
                else if (keyPattern == CommitKeyPattern.RightKey)
                    MoveNext_St2Gt(bp, cursor, newCursorInfo, newST, true, MoveNextCursorAction.NextField);
                else if (keyPattern == CommitKeyPattern.LeftKey)
                    MoveNext_St2Gt(bp, cursor, newCursorInfo, newST, true, MoveNextCursorAction.StayOnField);
                else if (keyPattern == CommitKeyPattern.DownKey)
                    MoveNext_St2Gt(bp, cursor, newCursorInfo, newST, false, MoveNextCursorAction.NextEvent);
                else if (keyPattern == CommitKeyPattern.UpKey)
                    MoveNext_St2Gt(bp, cursor, newCursorInfo, newST, false, MoveNextCursorAction.PreviousEvent);

                return;
            }

            string s = "";
            if (char.IsDigit(keyChar))
            {
                s = (bp.editVal.Trim() + keyChar).PadLeft(ST_MAXLEN);
                s = s.Substring(s.Length - ST_MAXLEN, ST_MAXLEN);
            }
            else if (keyChar == 0)
            {
                s = ST_SPACE + bp.editVal;
                s = s.Substring(s.Length - ST_MAXLEN - 1, ST_MAXLEN);
            }

            if (int.TryParse(s, out ni) && ni.IsBetween(ST_MINVALUE, ST_MAXVALUE))
                bp.editVal = s;
            else if (s.IsEmptyOrWhite())
                bp.editVal = s;
            else
                WinApi.Beep();

            if (bp.editVal.Trim().Length == ST_MAXLEN)
            {
                CursorInfo newCursorInfo = new CursorInfo();
                int ev = int.Parse(bp.editVal);

                if (parent.parent.OverwriteMode)
                    MoveNext_St2Gt(bp, cursor, newCursorInfo, ev, false, MoveNextCursorAction.NextEvent);
                else
                    MoveNext_St2Gt(bp, cursor, newCursorInfo, ev, true, MoveNextCursorAction.NextField);
            }
        }

        private void MoveNext_St2Gt(
            MIDIBankProgramEvent bp,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            int newST,
            bool newEditing,
            MoveNextCursorAction action)
        {
            try
            {
                ApplyCursorMove(
                    bp,
                    cursorInfo,
                    newCursorInfo,
                    action,
                    1,
                    GT_SPACE,
                    bp.ControlChange.ToString()
                );

                int oldST = bp.ST;
                bp.ST = newST;

                if (!newEditing) commit(bp);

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


        private void UpdateActive_ControlChange(MIDIBankProgramEvent bp, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;
            CursorInfo newCursorInfo = null;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(bp.editVal, bp.virVal, out ni)
                    || !ni.IsBetween(MIDIBankProgramEvent.CCMin, MIDIBankProgramEvent.CCMax))
                {
                    WinApi.Beep();
                    return;
                }

                newCursorInfo = new CursorInfo();

                if (keyPattern == CommitKeyPattern.EnterKey)
                {
                    if (parent.parent.OverwriteMode)
                        MoveNext_Gt2Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                    else
                        MoveNext_Gt2Vel(bp, cursor, newCursorInfo, ni, true, MoveNextCursorAction.NextField);
                }
                else if (keyPattern == CommitKeyPattern.RightKey)
                    MoveNext_Gt2Vel(bp, cursor, newCursorInfo, ni, true, MoveNextCursorAction.NextField);
                else if (keyPattern == CommitKeyPattern.LeftKey)
                    MoveNext_Gt2Vel(bp, cursor, newCursorInfo, ni, true, MoveNextCursorAction.StayOnField);
                else if (keyPattern == CommitKeyPattern.DownKey)
                    MoveNext_Gt2Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                else if (keyPattern == CommitKeyPattern.UpKey)
                    MoveNext_Gt2Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.PreviousEvent);

                return;
            }

            string s = "";
            if (char.IsDigit(keyChar))
            {
                s = (bp.editVal.Trim() + keyChar).PadLeft(GT_MAXLEN);
                s = s.Substring(s.Length - GT_MAXLEN, GT_MAXLEN);
            }
            else if (keyChar == 0)
            {
                s = GT_SPACE + bp.editVal;
                s = s.Substring(s.Length - GT_MAXLEN - 1, GT_MAXLEN);
            }

            if (int.TryParse(s, out ni) && ni.IsBetween(MIDIBankProgramEvent.CCMin, MIDIBankProgramEvent.CCMax))
                bp.editVal = s;
            else if (s.IsEmptyOrWhite())
                bp.editVal = s;
            else
                WinApi.Beep();

            if (bp.editVal.Trim().Length == GT_MAXLEN)
            {
                if (!int.TryParse(bp.editVal, out ni)) return;

                newCursorInfo = new CursorInfo();
                MoveNext_Gt2Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextField);
            }
        }

        private void MoveNext_Gt2Vel(
            MIDIBankProgramEvent bp,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            int newGt,
            bool newEditing,
            MoveNextCursorAction action)
        {
            try
            {
                ApplyCursorMove(
                    bp,
                    cursorInfo,
                    newCursorInfo,
                    action,
                    1,
                    VEL_SPACE,
                    bp.ProgramNumber.ToString()
                );

                int oldGt = bp.ControlChange;
                bp.ControlChange = (byte)newGt;

                if (!newEditing) commit(bp);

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


        private void UpdateActive_ProgramNumber(MIDIBankProgramEvent bp, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            int ni;
            CursorInfo newCursorInfo = null;

            if (keyChar == '\r')
            {
                if (!Common.TryParseEither(bp.editVal, bp.virVal, out ni)
                    || !ni.IsBetween(MIDIBankProgramEvent.PrgMin, MIDIBankProgramEvent.PrgMax))
                {
                    WinApi.Beep();
                    return;
                }

                newCursorInfo = new CursorInfo();

                if (keyPattern == CommitKeyPattern.EnterKey)
                {
                    if (parent.parent.OverwriteMode)
                        MoveNext_Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                    else
                        MoveNext_Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                }
                else if (keyPattern == CommitKeyPattern.RightKey)
                {
                    if (parent.parent.OverwriteMode)
                        MoveNext_Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                    else
                        MoveNext_Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                }
                else if (keyPattern == CommitKeyPattern.LeftKey)
                    MoveNext_Vel(bp, cursor, newCursorInfo, ni, true, MoveNextCursorAction.StayOnField);
                else if (keyPattern == CommitKeyPattern.DownKey)
                    MoveNext_Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                else if (keyPattern == CommitKeyPattern.UpKey)
                    MoveNext_Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.PreviousEvent);

                return;
            }

            string s = "";
            if (char.IsDigit(keyChar))
            {
                s = (bp.editVal.Trim() + keyChar).PadLeft(VEL_MAXLEN);
                s = s.Substring(s.Length - VEL_MAXLEN, VEL_MAXLEN);
            }
            else if (keyChar == 0)
            {
                s = VEL_SPACE + bp.editVal;
                s = s.Substring(s.Length - VEL_MAXLEN - 1, VEL_MAXLEN);
            }

            if (int.TryParse(s, out ni) && ni.IsBetween(MIDIBankProgramEvent.PrgMin, MIDIBankProgramEvent.PrgMax))
                bp.editVal = s;
            else if (s.IsEmptyOrWhite())
                bp.editVal = s;
            else
                WinApi.Beep();

            if (bp.editVal.Trim().Length == VEL_MAXLEN)
            {
                if (!int.TryParse(bp.editVal, out ni)) return;

                newCursorInfo = new CursorInfo();
                if (parent.parent.OverwriteMode)
                    MoveNext_Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                else
                    MoveNext_Vel(bp, cursor, newCursorInfo, ni, false, MoveNextCursorAction.NextField);
            }
        }

        private void MoveNext_Vel(
            MIDIBankProgramEvent bp,
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            int newVelocity,
            bool newEditing,
            MoveNextCursorAction action)
        {
            try
            {
                ApplyCursorMove(bp, cursorInfo, newCursorInfo, action, 0, "", "");

                int oldVelocity = bp.ProgramNumber;
                bp.ProgramNumber = (byte)newVelocity;

                if (!newEditing) commit(bp);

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
            MIDIBankProgramEvent bp,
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

            ApplyEditValAndVirVal(bp, action, nextEditVal, nextVirVal);
        }

        private void ApplyEditValAndVirVal(
            MIDIBankProgramEvent bp,
            MoveNextCursorAction action,
            string nextEditVal,
            string nextVirVal)
        {
            switch (action)
            {
                case MoveNextCursorAction.NextEvent:
                case MoveNextCursorAction.PreviousEvent:
                    bp.editVal = "";
                    bp.virVal = "";
                    break;

                case MoveNextCursorAction.NextField:
                    bp.editVal = nextEditVal;
                    bp.virVal = nextVirVal;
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
            var cmd = new EditBankProgramCommand(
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


        private void commit(MIDIBankProgramEvent pe)
        {
            pe.editing = false;

            MIDIBankProgramEvent.oST = pe.ST;
            MIDIBankProgramEvent.oControlChange = pe.ControlChange;
            MIDIBankProgramEvent.oProgramNumber = pe.ProgramNumber;
        }

        public override void Commit(MIDIEvent me, CursorInfo cursorInfo, CommitKeyPattern keyPattern)
        {
            if (!me.editing) return;

            MIDIBankProgramEvent bp = (MIDIBankProgramEvent)me;
            if (keyPattern == CommitKeyPattern.OtherKey)
            {
                CursorInfo newCursorInfo = new CursorInfo();
                // 入力値があればそれを使い、なければ元の値を使う
                if (!Common.TryParseEither(bp.editVal, bp.virVal, out int ni))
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
                        MoveNext_St2Gt(bp, cursorInfo, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                        break;

                    case 3:
                        if (!ni.IsBetween(MIDIBankProgramEvent.CCMin, MIDIBankProgramEvent.CCMax))
                        {
                            WinApi.Beep();
                            return;
                        }
                        MoveNext_Gt2Vel(bp, cursorInfo, newCursorInfo, ni, false, MoveNextCursorAction.NextField);
                        break;

                    case 4:
                        if (!ni.IsBetween(MIDIBankProgramEvent.PrgMin, MIDIBankProgramEvent.PrgMax))
                        {
                            WinApi.Beep();
                            return;
                        }

                        MoveNext_Vel(bp, cursorInfo, newCursorInfo, ni, false, MoveNextCursorAction.NextEvent);
                        break;
                }

                return;
            }

            // Enter / Arrow keys の場合は UpdateActiveXXX('\r') を呼ぶ
            switch (cursorInfo.Position)
            {
                case 2:
                    UpdateActive_St(bp, '\r', keyPattern, cursorInfo);
                    break;

                case 3:
                    UpdateActive_ControlChange(bp, '\r', keyPattern, cursorInfo);
                    break;

                case 4:
                    UpdateActive_ProgramNumber(bp, '\r', keyPattern, cursorInfo);
                    break;
            }

        }


    }
}
