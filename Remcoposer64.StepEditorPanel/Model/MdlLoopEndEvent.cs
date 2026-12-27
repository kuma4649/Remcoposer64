using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Command;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    /// <summary>
    /// ループ終了。編集できるのは繰り返し回数 (GT の欄) のみ
    /// </summary>
    public class MdlLoopEndEvent : MdlEvent
    {
        public new const string ClipboardStr = "LoopEnd";
        public override MIDIEventType Type => MIDIEventType.LoopEnd;

        public const int COUNTER_MAXVALUE = 255;
        public const int COUNTER_MAXLEN = 3;
        public const string COUNTER_SPACE = "   ";

        public MdlLoopEndEvent(EventManager parent) : base(parent)
        {
        }

        public override int AdjustCursorPosition(int rawPos) => 3;

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return ((MIDILoopEndEvent)me).LoopCounter.ToString();
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDILoopEndEvent le = (MIDILoopEndEvent)me;
            return $"{le.Meas + 1},{le.Step + 1}: {ClipboardStr}: {le.LoopCounter}";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            if (!int.TryParse(body, out int count) || !count.IsBetween(0, COUNTER_MAXVALUE))
            {
                WinApi.Beep();
                return null;
            }

            return new MIDILoopEndEvent()
            {
                Meas = meas,
                Step = step,
                LoopCounter = count
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            ((MIDILoopEndEvent)srcMe).LoopCounter = ((MIDILoopEndEvent)otherMe).LoopCounter;
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            MIDILoopEndEvent le = (MIDILoopEndEvent)me;

            me.editing = true;
            keyb.inputState = Keyboard.InputState.EditEvent;
            cursor.Position = 3;

            me.editVal = COUNTER_SPACE;
            me.virVal = le.LoopCounter.ToString().PadLeft(COUNTER_MAXLEN);
            le.backupLoopCounter = le.LoopCounter;

            return true;
        }

        public override bool UpdateActiveEvent(MIDIEvent me, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            if (!me.editing) return true;

            if (keyChar == '\b' && me.editVal.Length > 0)
            {
                me.editVal = "";
                return false;
            }

            if (keyChar == '\r')
            {
                Commit(me, cursor, keyPattern);
            }
            else
            {
                string s = "";
                if (char.IsDigit(keyChar))
                {
                    s = (me.editVal.Trim() + keyChar).PadLeft(COUNTER_MAXLEN);
                    s = s.Substring(s.Length - COUNTER_MAXLEN, COUNTER_MAXLEN);
                }
                else if (keyChar == 0) // Delete は末尾の1文字を削除
                {
                    s = COUNTER_SPACE + me.editVal;
                    s = s.Substring(s.Length - COUNTER_MAXLEN - 1, COUNTER_MAXLEN);
                }

                if (s.IsEmptyOrWhite() || (int.TryParse(s, out int ni) && ni.IsBetween(0, COUNTER_MAXVALUE)))
                    me.editVal = s;
                else
                    WinApi.Beep();

                // 最大文字数まで入力したら自動で確定する
                if (me.editVal.Trim().Length == COUNTER_MAXLEN)
                    Commit(me, cursor, CommitKeyPattern.EnterKey);
            }

            // 編集完了したとき挿入モードならカーソルを NoteName の位置に戻す
            if (!me.editing && !parent.parent.OverwriteMode)
                parent.parent.cursor.Position = 0;

            return !me.editing;
        }

        public override void Commit(MIDIEvent me, CursorInfo cursorInfo, CommitKeyPattern keyPattern)
        {
            if (!me.editing) return;

            MIDILoopEndEvent le = (MIDILoopEndEvent)me;

            // 入力値があればそれを使い、なければ現在の値を使う
            if (!int.TryParse(le.editVal, out int count)) count = le.LoopCounter;
            if (!count.IsBetween(0, COUNTER_MAXVALUE))
            {
                WinApi.Beep();
                return;
            }

            int step = keyPattern switch
            {
                CommitKeyPattern.LeftKey => 0,
                CommitKeyPattern.OtherKey => 0,
                CommitKeyPattern.UpKey => -1,
                _ => 1
            };
            bool newEditing = keyPattern == CommitKeyPattern.LeftKey;

            var newCursorInfo = new CursorInfo
            {
                Index = cursorInfo.Index,
                EventNode = cursorInfo.EventNode,
                Position = cursorInfo.Position
            };
            if (step > 0 && cursorInfo.EventNode.Next != null)
            {
                newCursorInfo.Index++;
                newCursorInfo.EventNode = cursorInfo.EventNode.Next;
            }
            else if (step < 0 && cursorInfo.EventNode.Previous != null)
            {
                newCursorInfo.Index--;
                newCursorInfo.EventNode = cursorInfo.EventNode.Previous;
            }

            int oldCount = le.LoopCounter;
            le.LoopCounter = count;

            if (!newEditing)
            {
                le.editing = false;
                le.editVal = "";
                le.virVal = "";
                MIDILoopEndEvent.oLoopCounter = count;
            }

            var cmd = new EditLoopEndEventCommand(
                parent,
                parent.parent,
                cursorInfo.Index,
                oldCount,
                cursorInfo.Index,
                cursorInfo.Position,
                true,
                count,
                newCursorInfo.Index,
                newCursorInfo.Position,
                newEditing
            );

            ExecuteUndoRedoCommand(cmd);
        }
    }
}
