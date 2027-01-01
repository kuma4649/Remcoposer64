using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Command;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    /// <summary>
    /// KeyChange。値 (0～31) を ST の欄で編集する (RCP と同じ位置)
    /// </summary>
    public class MdlKeyChangeEvent : MdlEvent
    {
        public new const string ClipboardStr = "KeyChange";
        public override MIDIEventType Type => MIDIEventType.KeyChange;

        public const int VALUE_MAXVALUE = 31;
        public const int VALUE_MAXLEN = 2;
        public const string VALUE_SPACE = "  ";

        public MdlKeyChangeEvent(EventManager parent) : base(parent)
        {
        }

        public override int AdjustCursorPosition(int rawPos) => 2;

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return ((MIDIKeyChangeEvent)me).KeyValue.ToString();
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIKeyChangeEvent ke = (MIDIKeyChangeEvent)me;
            return $"{ke.Meas + 1},{ke.Step + 1}: {ClipboardStr}: {ke.KeyValue}";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            if (!int.TryParse(body, out int value) || !value.IsBetween(0, VALUE_MAXVALUE))
            {
                WinApi.Beep();
                return null;
            }

            return new MIDIKeyChangeEvent()
            {
                Meas = meas,
                Step = step,
                KeyValue = value
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            ((MIDIKeyChangeEvent)srcMe).KeyValue = ((MIDIKeyChangeEvent)otherMe).KeyValue;
        }

        /// <summary>入力状態にする</summary>
        public static void BeginField(MIDIKeyChangeEvent ke)
        {
            ke.editVal = VALUE_SPACE;
            ke.virVal = ke.KeyValue.ToString().PadLeft(VALUE_MAXLEN);
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            me.editing = true;
            keyb.inputState = Keyboard.InputState.EditEvent;
            cursor.Position = 2;

            BeginField((MIDIKeyChangeEvent)me);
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
                    s = (me.editVal.Trim() + keyChar).PadLeft(VALUE_MAXLEN);
                    s = s.Substring(s.Length - VALUE_MAXLEN, VALUE_MAXLEN);
                }
                else if (keyChar == 0) // Delete は末尾の1文字を削除
                {
                    s = VALUE_SPACE + me.editVal;
                    s = s.Substring(s.Length - VALUE_MAXLEN - 1, VALUE_MAXLEN);
                }

                if (s.IsEmptyOrWhite() || (int.TryParse(s, out int ni) && ni.IsBetween(0, VALUE_MAXVALUE)))
                    me.editVal = s;
                else
                    WinApi.Beep();

                // 最大文字数まで入力したら自動で確定する
                if (me.editVal.Trim().Length == VALUE_MAXLEN)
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

            MIDIKeyChangeEvent ke = (MIDIKeyChangeEvent)me;

            // 入力値があればそれを使い、なければ現在の値を使う
            if (!int.TryParse(ke.editVal, out int value)) value = ke.KeyValue;
            if (!value.IsBetween(0, VALUE_MAXVALUE))
            {
                WinApi.Beep();
                return;
            }

            bool newEditing = keyPattern == CommitKeyPattern.LeftKey;
            int row = newEditing ? 0 : keyPattern == CommitKeyPattern.UpKey ? -1 : 1;

            var newCursorInfo = new CursorInfo
            {
                Index = cursorInfo.Index,
                EventNode = cursorInfo.EventNode,
                Position = cursorInfo.Position
            };
            if (row > 0 && cursorInfo.EventNode.Next != null)
            {
                newCursorInfo.Index++;
                newCursorInfo.EventNode = cursorInfo.EventNode.Next;
            }
            else if (row < 0 && cursorInfo.EventNode.Previous != null)
            {
                newCursorInfo.Index--;
                newCursorInfo.EventNode = cursorInfo.EventNode.Previous;
            }

            int oldValue = ke.KeyValue;
            ke.KeyValue = value;

            if (!newEditing)
            {
                ke.editing = false;
                ke.editVal = "";
                ke.virVal = "";
            }

            var cmd = new EditKeyChangeEventCommand(
                parent,
                parent.parent,
                cursorInfo.Index,
                oldValue,
                value,
                newCursorInfo.Index,
                newCursorInfo.Position,
                newEditing
            );

            ExecuteUndoRedoCommand(cmd);
        }
    }
}
