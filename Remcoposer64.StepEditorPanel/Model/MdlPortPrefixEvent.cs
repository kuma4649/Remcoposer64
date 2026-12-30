using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Command;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    /// <summary>
    /// PortPrefix。編集できるのは ST(2) とポート番号(3)
    /// </summary>
    public class MdlPortPrefixEvent : MdlEvent
    {
        public new const string ClipboardStr = "PortPre";
        public override MIDIEventType Type => MIDIEventType.MetaPortPrefix;

        public const int PORT_MAXVALUE = 255;
        public const int PORT_MAXLEN = 3;

        public MdlPortPrefixEvent(EventManager parent) : base(parent)
        {
        }

        public override int AdjustCursorPosition(int rawPos) => rawPos < 3 ? 2 : 3;

        private static int GetField(MIDIPortPrefixEvent pe, int position) => position < 3 ? pe.ST : pe.PortNumber;

        public static void SetField(MIDIPortPrefixEvent pe, int position, int value)
        {
            if (position < 3) pe.ST = value;
            else pe.PortNumber = value;
        }

        private static int MaxLen(int position) => position < 3 ? ST_MAXLEN : PORT_MAXLEN;

        private static int MaxValue(int position) => position < 3 ? ST_MAXVALUE : PORT_MAXVALUE;

        /// <summary>指定した欄を入力状態にする</summary>
        public static void BeginField(MIDIPortPrefixEvent pe, int position)
        {
            pe.editVal = new string(' ', MaxLen(position));
            pe.virVal = GetField(pe, position).ToString().PadLeft(MaxLen(position));
        }

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return GetField((MIDIPortPrefixEvent)me, cursorInfo.Position).ToString();
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIPortPrefixEvent pe = (MIDIPortPrefixEvent)me;
            return $"{pe.Meas + 1},{pe.Step + 1}: {ClipboardStr}: {pe.ST}, {pe.PortNumber}";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 2) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[1], out byte port)) { WinApi.Beep(); return null; }

            return new MIDIPortPrefixEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                PortNumber = port
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            ((MIDIPortPrefixEvent)srcMe).PortNumber = ((MIDIPortPrefixEvent)otherMe).PortNumber;
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            me.editing = true;
            keyb.inputState = Keyboard.InputState.EditEvent;
            // 挿入モードではポート番号から入力する
            cursor.Position = parent.parent.OverwriteMode ? AdjustCursorPosition(cursor.Position) : 3;

            BeginField((MIDIPortPrefixEvent)me, cursor.Position);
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

            MIDIPortPrefixEvent pe = (MIDIPortPrefixEvent)me;
            int position = cursorInfo.Position;

            // 入力値があればそれを使い、なければ現在の値を使う
            if (!int.TryParse(pe.editVal, out int value)) value = GetField(pe, position);
            if (!value.IsBetween(0, MaxValue(position)))
            {
                WinApi.Beep();
                return;
            }

            // ST で → (上書き以外は Enter も) のときはポート番号へ移る
            bool toPort = position < 3
                && (keyPattern == CommitKeyPattern.RightKey
                    || (keyPattern == CommitKeyPattern.EnterKey && !parent.parent.OverwriteMode));
            bool newEditing = toPort || keyPattern == CommitKeyPattern.LeftKey;
            int row = newEditing ? 0 : keyPattern == CommitKeyPattern.UpKey ? -1 : 1;
            int nextPosition = toPort ? 3 : position;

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

            int oldValue = GetField(pe, position);
            SetField(pe, position, value);

            if (!newEditing)
            {
                pe.editing = false;
                pe.editVal = "";
                pe.virVal = "";
            }
            else if (toPort)
            {
                BeginField(pe, nextPosition);
            }

            var cmd = new EditPortPrefixEventCommand(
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
