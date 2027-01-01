using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Command;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    /// <summary>
    /// KeyScan。編集できるのは ST(2) と操作の番号(3)
    /// </summary>
    public class MdlKeyScanEvent : MdlEvent
    {
        public new const string ClipboardStr = "KeyScan";
        public override MIDIEventType Type => MIDIEventType.KeyScan;

        public const int CODE_MAXVALUE = 127;
        public const int CODE_MAXLEN = 3;

        public MdlKeyScanEvent(EventManager parent) : base(parent)
        {
        }

        public override int AdjustCursorPosition(int rawPos) => rawPos < 3 ? 2 : 3;

        private static int GetField(MIDIKeyScanEvent ke, int position) => position < 3 ? ke.ST : ke.KeyCode;

        public static void SetField(MIDIKeyScanEvent ke, int position, int value)
        {
            if (position < 3) ke.ST = value;
            else ke.KeyCode = value;
        }

        private static int MaxLen(int position) => position < 3 ? ST_MAXLEN : CODE_MAXLEN;

        private static int MaxValue(int position) => position < 3 ? ST_MAXVALUE : CODE_MAXVALUE;

        /// <summary>指定した欄を入力状態にする</summary>
        public static void BeginField(MIDIKeyScanEvent ke, int position)
        {
            ke.editVal = new string(' ', MaxLen(position));
            ke.virVal = GetField(ke, position).ToString().PadLeft(MaxLen(position));
        }

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return GetField((MIDIKeyScanEvent)me, cursorInfo.Position).ToString();
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIKeyScanEvent ke = (MIDIKeyScanEvent)me;
            return $"{ke.Meas + 1},{ke.Step + 1}: {ClipboardStr}: {ke.ST}, {ke.KeyCode}";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 2) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!int.TryParse(vals[1], out int code) || !code.IsBetween(0, CODE_MAXVALUE)) { WinApi.Beep(); return null; }

            return new MIDIKeyScanEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                KeyCode = code
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            ((MIDIKeyScanEvent)srcMe).KeyCode = ((MIDIKeyScanEvent)otherMe).KeyCode;
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            me.editing = true;
            keyb.inputState = Keyboard.InputState.EditEvent;
            // 挿入モードでは ST から入力する
            cursor.Position = parent.parent.OverwriteMode ? AdjustCursorPosition(cursor.Position) : 2;

            BeginField((MIDIKeyScanEvent)me, cursor.Position);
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
                int position = cursor.Position;
                int len = MaxLen(position);
                string s = "";
                if (char.IsDigit(keyChar))
                {
                    s = (me.editVal.Trim() + keyChar).PadLeft(len);
                    s = s.Substring(s.Length - len, len);
                }
                else if (keyChar == 0) // Delete は末尾の1文字を削除
                {
                    s = new string(' ', len) + me.editVal;
                    s = s.Substring(s.Length - len - 1, len);
                }

                if (s.IsEmptyOrWhite() || (int.TryParse(s, out int ni) && ni.IsBetween(0, MaxValue(position))))
                    me.editVal = s;
                else
                    WinApi.Beep();

                // 最大文字数まで入力したら自動で確定する
                if (me.editVal.Trim().Length == len)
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

            MIDIKeyScanEvent ke = (MIDIKeyScanEvent)me;
            int position = cursorInfo.Position;

            // 入力値があればそれを使い、なければ現在の値を使う
            if (!int.TryParse(ke.editVal, out int value)) value = GetField(ke, position);
            if (!value.IsBetween(0, MaxValue(position)))
            {
                WinApi.Beep();
                return;
            }

            // ST で → (上書き以外は Enter も) のときは操作の番号へ移る
            bool toCode = position < 3
                && (keyPattern == CommitKeyPattern.RightKey
                    || (keyPattern == CommitKeyPattern.EnterKey && !parent.parent.OverwriteMode));
            bool newEditing = toCode || keyPattern == CommitKeyPattern.LeftKey;
            int row = newEditing ? 0 : keyPattern == CommitKeyPattern.UpKey ? -1 : 1;
            int nextPosition = toCode ? 3 : position;

            var newCursorInfo = new CursorInfo
            {
                Index = cursorInfo.Index,
                EventNode = cursorInfo.EventNode,
                Position = nextPosition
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

            int oldValue = GetField(ke, position);
            SetField(ke, position, value);

            if (!newEditing)
            {
                ke.editing = false;
                ke.editVal = "";
                ke.virVal = "";
            }
            else if (toCode)
            {
                BeginField(ke, nextPosition);
            }

            var cmd = new EditKeyScanEventCommand(
                parent,
                parent.parent,
                cursorInfo.Index,
                position,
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
