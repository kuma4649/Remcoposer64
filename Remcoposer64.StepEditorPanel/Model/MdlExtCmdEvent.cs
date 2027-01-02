using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Command;
using static Remcoposer64.StepEditorPanelControl.Keyboard;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    /// <summary>
    /// 外部コマンド。編集できるのは ST(2)、種類(3)、コマンド文字列(4)
    /// </summary>
    public class MdlExtCmdEvent : MdlEvent
    {
        public new const string ClipboardStr = "ExtCmd";
        public override MIDIEventType Type => MIDIEventType.OutSideProc;

        public const int KIND_MAXVALUE = 1;
        public const int KIND_MAXLEN = 1;
        public const int TEXT_POSITION = 4;

        // 文字列入力の状態 (描画と IME が参照する)
        public int CaretIndex;
        public string Composition = "";
        public int IMECursorPos;
        public int TextDrawX;
        public int TextDrawY;
        private string backupText = "";

        public MdlExtCmdEvent(EventManager parent) : base(parent)
        {
        }

        public override int AdjustCursorPosition(int rawPos) => rawPos < 3 ? 2 : (rawPos == 3 ? 3 : TEXT_POSITION);

        private static int MaxLen(int position) => position < 3 ? ST_MAXLEN : KIND_MAXLEN;

        private static int MaxValue(int position) => position < 3 ? ST_MAXVALUE : KIND_MAXVALUE;

        private static int GetNumber(MIDIExtCmdEvent ee, int position) => position < 3 ? ee.ST : ee.Kind;

        /// <summary>指定した欄を入力状態にする</summary>
        public void BeginField(MIDIExtCmdEvent ee, int position)
        {
            if (position == TEXT_POSITION)
            {
                ee.editVal = "";
                ee.virVal = "";
                backupText = ee.Command ?? "";
                CaretIndex = backupText.Length;
                Composition = "";
                IMECursorPos = 0;
            }
            else
            {
                ee.editVal = new string(' ', MaxLen(position));
                ee.virVal = GetNumber(ee, position).ToString().PadLeft(MaxLen(position));
            }
        }

        /// <summary>カーソル位置の文字列を書き換える</summary>
        public void InsertText(MIDIExtCmdEvent ee, string text)
        {
            string command = ee.Command ?? "";
            int caret = Math.Clamp(CaretIndex, 0, command.Length);
            ee.Command = command.Insert(caret, text);
            CaretIndex = caret + text.Length;
        }

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            var ee = (MIDIExtCmdEvent)me;
            int position = AdjustCursorPosition(cursorInfo.Position);
            return position == TEXT_POSITION ? ee.Command ?? "" : GetNumber(ee, position).ToString();
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            var ee = (MIDIExtCmdEvent)me;
            return $"{ee.Meas + 1},{ee.Step + 1}: {ClipboardStr}: {ee.ST}, {ee.Kind}, {ee.Command}";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            // 文字列にはカンマが入るので、分割は3つまで
            var vals = body.Split(',', 3);
            if (vals.Length < 2) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!int.TryParse(vals[1], out int kind) || !kind.IsBetween(0, KIND_MAXVALUE)) { WinApi.Beep(); return null; }

            return new MIDIExtCmdEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                Kind = kind,
                Command = vals.Length > 2 ? vals[2].TrimStart(' ') : ""
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            ((MIDIExtCmdEvent)srcMe).Kind = ((MIDIExtCmdEvent)otherMe).Kind;
            ((MIDIExtCmdEvent)srcMe).Command = ((MIDIExtCmdEvent)otherMe).Command;
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            // Esc で戻せるように、書き換える前の内容を取っておく
            parent.parent.backupEvent = me.Clone();

            me.editing = true;
            keyb.inputState = InputState.EditEvent;
            // 挿入モードでは ST から入力する
            cursor.Position = parent.parent.OverwriteMode ? AdjustCursorPosition(cursor.Position) : 2;

            BeginField((MIDIExtCmdEvent)me, cursor.Position);
            return true;
        }

        public override void EndEdit(MIDIEvent me, Keyboard keyb)
        {
            Composition = "";
            base.EndEdit(me, keyb);
        }

        public override bool UpdateActiveEvent(MIDIEvent me, char keyChar, CommitKeyPattern keyPattern, CursorInfo cursor)
        {
            if (!me.editing) return true;

            var ee = (MIDIExtCmdEvent)me;
            int position = AdjustCursorPosition(cursor.Position);

            if (keyChar == '\r')
            {
                Commit(me, cursor, keyPattern);
            }
            else if (position == TEXT_POSITION)
            {
                if (keyChar == '\b')
                {
                    if (CaretIndex > 0)
                    {
                        ee.Command = ee.Command.Remove(CaretIndex - 1, 1);
                        CaretIndex--;
                    }
                }
                else if (!char.IsControl(keyChar))
                {
                    InsertText(ee, keyChar.ToString());
                }
                return false;
            }
            else
            {
                if (keyChar == '\b' && me.editVal.Length > 0)
                {
                    me.editVal = "";
                    return false;
                }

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

            var ee = (MIDIExtCmdEvent)me;
            int position = AdjustCursorPosition(cursorInfo.Position);

            var oldValue = (ee.ST, ee.Kind, ee.Command);

            if (position == TEXT_POSITION)
            {
                // 文字列は入力中に書き換えているので、元の値は控えから取る
                oldValue.Command = backupText;
            }
            else
            {
                // 入力値があればそれを使い、なければ現在の値を使う
                if (!int.TryParse(ee.editVal, out int value)) value = GetNumber(ee, position);
                if (!value.IsBetween(0, MaxValue(position)))
                {
                    WinApi.Beep();
                    return;
                }
                if (position < 3) ee.ST = value;
                else ee.Kind = value;
            }

            // → (上書き以外は Enter も) のときは次の欄へ移る
            bool toNext = position < TEXT_POSITION
                && (keyPattern == CommitKeyPattern.RightKey
                    || (keyPattern == CommitKeyPattern.EnterKey && !parent.parent.OverwriteMode));
            int row = toNext ? 0 : keyPattern == CommitKeyPattern.UpKey ? -1 : 1;
            int nextPosition = toNext ? position + 1 : position;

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

            var newValue = (ee.ST, ee.Kind, ee.Command);

            Composition = "";
            if (toNext)
            {
                BeginField(ee, nextPosition);
            }
            else
            {
                ee.editing = false;
                ee.editVal = "";
                ee.virVal = "";
            }

            var cmd = new EditExtCmdEventCommand(
                parent,
                parent.parent,
                cursorInfo.Index,
                position,
                oldValue,
                newValue,
                newCursorInfo.Index,
                newCursorInfo.Position,
                toNext
            );

            ExecuteUndoRedoCommand(cmd);
        }

        /// <summary>← → で文字列内のカーソルを動かす。処理した場合は true</summary>
        public bool MoveCaret(Keyboard kbd, MIDIExtCmdEvent ee, StepEditorPanel panel, int delta)
        {
            if (AdjustCursorPosition(panel.cursor.Position) != TEXT_POSITION) return false;

            if (ee.editing && kbd.inputState == InputState.EditEvent)
            {
                if (!panel.imeMode)
                    CaretIndex = Math.Clamp(CaretIndex + delta, 0, ee.Command.Length);
                panel.ScreenUpdate();
                return true;
            }

            // 上書きモードでは → で入力を始める (← は前の欄へ)
            if (delta > 0 && panel.OverwriteMode && kbd.inputState == InputState.None)
            {
                BeginEdit(ee, panel.cursor, kbd);
                panel.ScreenUpdate();
                return true;
            }

            return false;
        }

        /// <summary>Delete キー。行の削除に進ませない場合は true</summary>
        public bool DeleteChar(Keyboard kbd, MIDIEvent me, StepEditorPanel panel)
        {
            var ee = (MIDIExtCmdEvent)me;
            if (AdjustCursorPosition(panel.cursor.Position) != TEXT_POSITION) return false;

            if (!ee.editing)
            {
                bool selected = panel.cursor.MultiSelectIndices.Count > 0
                    || panel.cursor.SelectionStart != panel.cursor.SelectionEnd;
                if (!panel.OverwriteMode || selected) return false;

                WinApi.Beep();
                return true;
            }

            if (CaretIndex < ee.Command.Length)
            {
                ee.Command = ee.Command.Remove(CaretIndex, 1);
                panel.Invalidate();
            }
            return true;
        }
    }
}
