using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Command;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    /// <summary>
    /// ユーザーエクスクルーシブ (UsrExc0～7)。8種類を番号違いのインスタンスで扱う
    /// </summary>
    public class MdlUsrExEvent : MdlEvent
    {
        private const string ClipboardPrefix = "UsrExc";
        private readonly MIDIEventType type;
        public override MIDIEventType Type => type;

        public MdlUsrExEvent(EventManager parent, MIDIEventType type) : base(parent)
        {
            this.type = type;
        }

        public static string GetLabel(MIDIEventType type)
        {
            return ClipboardPrefix + (type - MIDIEventType.UserExclusive1);
        }

        public static bool IsClipboardStr(string str)
        {
            return str.Length == ClipboardPrefix.Length + 1
                && str.StartsWith(ClipboardPrefix)
                && str[^1] >= '0' && str[^1] <= '7';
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

        private static int GetField(MIDIUsrExEvent ue, int position)
        {
            return position switch
            {
                < 3 => ue.ST,
                < 4 => ue.GT,
                _ => ue.VEL
            };
        }

        public static void SetField(MIDIUsrExEvent ue, int position, int value)
        {
            switch (position)
            {
                case 2: ue.ST = value; break;
                case 3: ue.GT = (byte)value; break;
                default: ue.VEL = (byte)value; break;
            }
        }

        private static int MaxLen(int position) => position == 2 ? ST_MAXLEN : position == 3 ? GT_MAXLEN : VEL_MAXLEN;

        private static int MaxValue(int position) => position == 2 ? ST_MAXVALUE : VEL_MAXVALUE;

        private static string Blank(int position) => position == 2 ? ST_SPACE : position == 3 ? GT_SPACE : VEL_SPACE;

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return GetField((MIDIUsrExEvent)me, cursorInfo.Position).ToString();
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIUsrExEvent ue = (MIDIUsrExEvent)me;
            return $"{ue.Meas + 1},{ue.Step + 1}: {GetLabel(ue.Type)}: {ue.ST}, {ue.GT}, {ue.VEL}";
        }

        public static MIDIEvent FromClipboardBody(string str, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 3) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[1], out byte gt)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[2], out byte vel)) { WinApi.Beep(); return null; }

            return new MIDIUsrExEvent(MIDIEventType.UserExclusive1 + (str[^1] - '0'))
            {
                Meas = meas,
                Step = step,
                ST = st,
                GT = gt,
                VEL = vel
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            var src = (MIDIUsrExEvent)srcMe;
            var other = (MIDIUsrExEvent)otherMe;

            src.GT = other.GT;
            src.VEL = other.VEL;
        }

        /// <summary>指定した欄を入力状態にする</summary>
        public static void BeginField(MIDIUsrExEvent ue, int position)
        {
            ue.editVal = Blank(position);
            ue.virVal = GetField(ue, position).ToString().PadLeft(MaxLen(position));
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            me.editing = true;

            keyb.inputState = Keyboard.InputState.EditEvent;
            cursor.Position = AdjustCursorPosition(cursor.Position);
            if (!parent.parent.OverwriteMode) cursor.Position = 2;

            BeginField((MIDIUsrExEvent)me, cursor.Position);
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
                    s = Blank(position) + me.editVal;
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

            MIDIUsrExEvent ue = (MIDIUsrExEvent)me;
            int position = cursorInfo.Position;

            // 入力値があればそれを使い、なければ現在の値を使う
            if (!int.TryParse(ue.editVal, out int value)) value = GetField(ue, position);
            if (!value.IsBetween(0, MaxValue(position)))
            {
                WinApi.Beep();
                return;
            }

            // 次の移動先: 1=次の行, -1=前の行, 0=同じ行
            bool overwrite = parent.parent.OverwriteMode;
            int row = 0;
            int nextPosition = position;
            bool newEditing = false;

            if (keyPattern == CommitKeyPattern.LeftKey)
                newEditing = true;
            else if (keyPattern == CommitKeyPattern.UpKey)
                row = -1;
            else if (keyPattern == CommitKeyPattern.DownKey || position == 4
                     || (keyPattern == CommitKeyPattern.OtherKey && position == 2)
                     || (keyPattern == CommitKeyPattern.EnterKey && overwrite))
                row = 1;
            else
            {
                nextPosition = position + 1;
                newEditing = keyPattern != CommitKeyPattern.OtherKey;
            }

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

            int oldValue = GetField(ue, position);
            SetField(ue, position, value);

            if (!newEditing)
            {
                ue.editing = false;
                ue.editVal = "";
                ue.virVal = "";
            }
            else if (nextPosition != position)
            {
                BeginField(ue, nextPosition);
            }

            var cmd = new EditUsrExEventCommand(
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
