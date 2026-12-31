using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Command;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    /// <summary>
    /// MIDI CH。編集できるのは ST(2) とチャンネル番号(3)
    /// </summary>
    public class MdlMidiChEvent : MdlEvent
    {
        public new const string ClipboardStr = "MIDI CH";
        public override MIDIEventType Type => MIDIEventType.MIDICh;

        /// <summary>0:出力なし、1～16:ポートA、17～32:ポートB</summary>
        public const int CH_MAXVALUE = 32;
        public const int CH_MAXLEN = 2;

        public MdlMidiChEvent(EventManager parent) : base(parent)
        {
        }

        public override int AdjustCursorPosition(int rawPos) => rawPos < 3 ? 2 : 3;

        private static int GetField(MIDIMidiChEvent ce, int position) => position < 3 ? ce.ST : ce.ChannelNumber;

        public static void SetField(MIDIMidiChEvent ce, int position, int value)
        {
            if (position < 3) ce.ST = value;
            else ce.ChannelNumber = value;
        }

        private static int MaxLen(int position) => position < 3 ? ST_MAXLEN : CH_MAXLEN;

        private static int MaxValue(int position) => position < 3 ? ST_MAXVALUE : CH_MAXVALUE;

        /// <summary>指定した欄を入力状態にする</summary>
        public static void BeginField(MIDIMidiChEvent ce, int position)
        {
            ce.editVal = new string(' ', MaxLen(position));
            ce.virVal = GetField(ce, position).ToString().PadLeft(MaxLen(position));
        }

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return GetField((MIDIMidiChEvent)me, cursorInfo.Position).ToString();
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIMidiChEvent ce = (MIDIMidiChEvent)me;
            return $"{ce.Meas + 1},{ce.Step + 1}: {ClipboardStr}: {ce.ST}, {ce.ChannelNumber}";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 2) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!int.TryParse(vals[1], out int ch) || !ch.IsBetween(0, CH_MAXVALUE)) { WinApi.Beep(); return null; }

            return new MIDIMidiChEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                ChannelNumber = ch
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            ((MIDIMidiChEvent)srcMe).ChannelNumber = ((MIDIMidiChEvent)otherMe).ChannelNumber;
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            me.editing = true;
            keyb.inputState = Keyboard.InputState.EditEvent;
            // 挿入モードではチャンネル番号から入力する
            cursor.Position = parent.parent.OverwriteMode ? AdjustCursorPosition(cursor.Position) : 3;

            BeginField((MIDIMidiChEvent)me, cursor.Position);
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

            MIDIMidiChEvent ce = (MIDIMidiChEvent)me;
            int position = cursorInfo.Position;

            // 入力値があればそれを使い、なければ現在の値を使う
            if (!int.TryParse(ce.editVal, out int value)) value = GetField(ce, position);
            if (!value.IsBetween(0, MaxValue(position)))
            {
                WinApi.Beep();
                return;
            }

            // ST で → (上書き以外は Enter も) のときはチャンネル番号へ移る
            bool toCh = position < 3
                && (keyPattern == CommitKeyPattern.RightKey
                    || (keyPattern == CommitKeyPattern.EnterKey && !parent.parent.OverwriteMode));
            bool newEditing = toCh || keyPattern == CommitKeyPattern.LeftKey;
            int row = newEditing ? 0 : keyPattern == CommitKeyPattern.UpKey ? -1 : 1;
            int nextPosition = toCh ? 3 : position;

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

            int oldValue = GetField(ce, position);
            SetField(ce, position, value);

            if (!newEditing)
            {
                ce.editing = false;
                ce.editVal = "";
                ce.virVal = "";
            }
            else if (toCh)
            {
                BeginField(ce, nextPosition);
            }

            var cmd = new EditMidiChEventCommand(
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
