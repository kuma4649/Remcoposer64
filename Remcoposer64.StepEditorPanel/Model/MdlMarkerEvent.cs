using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Command;
using static Remcoposer64.StepEditorPanelControl.Keyboard;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    public class MdlMarkerEvent : MdlEvent
    {
        public new const string ClipboardStr = "Marker";
        public override MIDIEventType Type => MIDIEventType.MetaMarker;

        public bool memoBoxSwitch;
        public string memoBoxText = "";
        public int memoBoxDrawX;
        public int memoBoxDrawY;
        public int memoBoxDrawWidth;
        public int memoBoxDrawHeight;
        public int memoBoxCaretIndex = 0;
        public string memoBoxComposition = "";
        public string memoBoxBackupText = "";
        public int memoBoxBackupCaretIndex = 0;
        public int memoBoxBackupCursorIndex = 0;
        internal int IMECursorPos = 0;

        public MdlMarkerEvent(EventManager parent) : base(parent)
        {
            //virVal = " ";//編集モードに入っていることを示すために、virValを空白に設定
        }

        public override bool BeginEdit(MIDIEvent me, CursorInfo cursor, Keyboard keyb)
        {
            keyb.inputState = Keyboard.InputState.EditEvent;
            UpdateMemoBoxInfo(parent.parent);

            memoBoxComposition = "";
            memoBoxSwitch = true;
            memoBoxText = ((MIDIMarkerEvent)me).Text ?? "";
            memoBoxCaretIndex = memoBoxText.Length;
            me.editing = true;
            memoBoxBackupText = memoBoxText;
            memoBoxBackupCaretIndex = memoBoxCaretIndex;
            memoBoxBackupCursorIndex = cursor.Index;

            return true;
        }

        public override bool UpdateActiveEvent(
            MIDIEvent me,
            char keyChar,
            CommitKeyPattern keyPattern,
            CursorInfo cursor)
        {

            MIDIMarkerEvent mme = (MIDIMarkerEvent)me;
            // ① 通常文字入力（Enter / Backspace / ESC 以外）
            if (keyChar != '\r' && keyChar != '\b' && keyChar != '\u001b')
            {
                memoBoxText = memoBoxText.Insert(memoBoxCaretIndex, keyChar.ToString());
                memoBoxCaretIndex++;
                mme.Text = memoBoxText;
            }

            // ② Backspace
            if (keyChar == '\b')
            {
                if (memoBoxCaretIndex > 0)
                {
                    memoBoxText = memoBoxText.Remove(memoBoxCaretIndex - 1, 1);
                    memoBoxCaretIndex--;
                    mme.Text = memoBoxText;
                }
            }

            // ③ 編集終了判定（NoteEvent と同じ）
            // Enter / ↑ / ↓ / その他のキーで確定
            if (keyPattern == CommitKeyPattern.EnterKey
                || keyPattern == CommitKeyPattern.UpKey
                || keyPattern == CommitKeyPattern.DownKey
                //|| keyPattern == CommitKeyPattern.RightKey 
                //|| keyPattern == CommitKeyPattern.LeftKey
                //|| keyPattern == CommitKeyPattern.OtherKey
                )
            {
                me.editing = false;
                return true; // ★ 編集終了
            }

            // ④ 編集継続
            me.editing = true;
            return false; // ★ 編集継続
        }

        private void ApplyUndoRedo(
            CursorInfo cursorInfo,
            CursorInfo newCursorInfo,
            string oldText,
            string newText,
            int oldCaretPos,
            int newCaretPos,
            bool oldEditing,
            bool newEditing)
        {
            var cmd = new EditMarkerEventCommand(
                parent,
                parent.parent,
                cursorInfo.Index,
                oldText,
                newText,
                cursorInfo.Index,
                oldCaretPos,
                newCursorInfo.Index,
                newCaretPos,
                oldEditing,
                newEditing
            );

            ExecuteUndoRedoCommand(cmd);
        }

        public override void Commit(MIDIEvent me, CursorInfo cursorInfo, CommitKeyPattern keyPattern)
        {
            ((MIDIMarkerEvent)me).Text = memoBoxText;

            bool oldEditing = me.editing;
            me.editing = false;

            // ApplyUndoRedo 呼び出し
            ApplyUndoRedo(
                cursorInfo,
                cursorInfo,
                memoBoxBackupText,
                memoBoxText,
                memoBoxBackupCaretIndex,
                memoBoxCaretIndex,
                oldEditing,
                false
            );
        }

        public override string GetVal(MIDIEvent me, CursorInfo cursorInfo)
        {
            return ((MIDIMarkerEvent)me).Text;
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIMarkerEvent mme = (MIDIMarkerEvent)me;
            return $"{mme.Meas + 1},{mme.Step + 1}: {ClipboardStr}: {mme.Text}";
        }

        public static MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 3) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!int.TryParse(vals[1], out int cc)) { WinApi.Beep(); return null; }
            if (!int.TryParse(vals[2], out int val)) { WinApi.Beep(); return null; }

            return new MIDIMarkerEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                Text = body,
            };
        }

        public override void CopyFrom(MIDIEvent srcMe, MIDIEvent otherMe, MdlEvent otherMdle)
        {
            base.CopyFrom(srcMe, otherMe, otherMdle);

            var n = (MIDIMarkerEvent)otherMe;
            n.CopyFrom(otherMe);

            //((MIDIMemoEvent)srcMe).GT = n.GT;
            ((MIDIMarkerEvent)srcMe).Text = n.Text;
        }

        public override void EndEdit(MIDIEvent me, Keyboard keyb)
        {
            memoBoxSwitch = false;
            // composition を破棄して確定
            memoBoxCaretIndex = memoBoxText.Length;

            base.EndEdit(me, keyb);
        }

        public void UpdateMemoBoxInfo(StepEditorPanelControl.StepEditorPanel panel)
        {
            int row = panel.cursor.Index - panel.scrollOffset;

            int noteColumnOffset = (panel.columnWidths[1] + panel.columnWidths[3]) * panel.charWidth;
            memoBoxDrawX = (int)(panel.charWidth * 1.2f + noteColumnOffset);
            memoBoxDrawY = (1 + row) * panel.lineHeight;

            memoBoxDrawWidth = 200;        // 必要なら panel から計算
            memoBoxDrawHeight = panel.lineHeight;
        }

        public bool MoveCursorRight(Keyboard kbd,
            MIDIMarkerEvent me,
            StepEditorPanel parent,
            InputState inputState)
        {
            if (memoBoxSwitch)
            {
                memoBoxCaretIndex = Math.Min(memoBoxText.Length, memoBoxCaretIndex + 1);
                UpdateMemoBoxInfo(parent);
                parent.ScreenUpdate();
                return true;
            }

            // ★ MarkerEvent 非編集時に右キーで編集開始
            if (inputState == InputState.None && parent.OverwriteMode)
            {
                memoBoxSwitch = true;
                BeginEdit(me, parent.cursor, kbd);
                memoBoxCaretIndex = me.Text.Length;   // 右端
                parent.ScreenUpdate();
                return true;
            }

            return false;
        }

        public bool MoveCursorLeft(Keyboard kbd,
            MIDIMarkerEvent me,
            StepEditorPanel parent,
            InputState inputState)
        {
            if (memoBoxSwitch)
            {
                if (parent.imeMode == false)
                {
                    memoBoxCaretIndex = Math.Max(0, memoBoxCaretIndex - 1);
                    UpdateMemoBoxInfo(parent);
                    parent.ScreenUpdate();
                    return true;
                }
            }
            else
            {
                // ★ MemoEvent 非編集時に左キーで編集開始
                if (inputState == InputState.None && parent.OverwriteMode)
                {
                    memoBoxSwitch = true;
                    BeginEdit(me, parent.cursor, kbd);
                    memoBoxCaretIndex = Math.Max(0, me.Text.Length - 1); // 右端−1
                    parent.ScreenUpdate();
                    return true;
                }
            }

            return false;
        }

        public bool DeleteEvent(MIDIEvent activeEvent, StepEditorPanel parent)
        {
            if (!(activeEvent is MIDIMarkerEvent aevt)) return false;
            if (!activeEvent.editing) return false;
            if (!memoBoxSwitch) return false;

            // ★ MarkerEvent 編集中なら文字削除にする
            if (memoBoxCaretIndex < memoBoxText.Length)
            {
                memoBoxText = memoBoxText.Remove(memoBoxCaretIndex, 1);
                aevt.Text = memoBoxText;
                parent.Invalidate();
            }

            return true; // ★ イベント削除ロジックに行かせない
        }

    }
}
