using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;
using Remcoposer64.StepEditorPanelControl.Model;
using System.Diagnostics;

namespace Remcoposer64.StepEditorPanelControl
{
    public class Keyboard
    {
        private StepEditorPanel parent;
        private bool CancelKeyPress = false;

        // 現在の入力状態
        public InputState inputState = InputState.None;

        public char lastKeyChar { get; private set; }

        public enum InputState
        {
            None,
            EditEvent,
        }

        public Keyboard(StepEditorPanel parent)
        {
            this.parent = parent;
        }


        /// <summary>
        /// このメソッドはHandleKeyPressよりも先に処理される
        /// </summary>
        /// <param name="keyData"></param>
        public void HandleKeyDown(KeyEventArgs e)
        {

            uint keyData = (uint)e.KeyData;
            // ★モディファイア除去
            Keys key = (Keys)(keyData & (uint)Keys.KeyCode);
            // モディファイアキーの状態を取得
            bool ctrl = (keyData & (uint)Keys.Control) != 0;
            bool shift = (keyData & (uint)Keys.Shift) != 0;
            bool alt = (keyData & (uint)Keys.Alt) != 0;
            Debug.WriteLine($"KeyDownEvent: {key}, Ctrl: {ctrl}, Shift: {shift}, Alt: {alt}");

            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            CancelKeyPress = false;


            //CCのポップアップウィンドウが表示中の場合はカーソルキーなどの情報を渡して処理終了
            var ccForm = parent.CCcandidateForm;
            // ★ 先に候補フォームが表示中かチェック
            if (ccForm != null && ccForm.Visible)
            {
                switch (key)
                {
                    case Keys.Up:
                    case Keys.Down:
                    case Keys.Left:
                    case Keys.Right:
                    case Keys.Enter:
                        ccForm.MoveSelection(key);
                        CancelKeyPress = true;
                        return;
                    case Keys.Escape:
                        ccForm.Visible = false;
                        CancelKeyPress = true;
                        return;
                }
                return;
            }

            //ProgramControlのポップアップウィンドウが表示中の場合はカーソルキーなどの情報を渡して処理終了
            var pcForm = parent.PCcandidateForm;
            // ★ 先に候補フォームが表示中かチェック
            if (pcForm != null && pcForm.Visible)
            {
                switch (key)
                {
                    case Keys.Up:
                    case Keys.Down:
                    case Keys.Left:
                    case Keys.Right:
                    case Keys.Enter:
                        pcForm.MoveSelection(key);
                        CancelKeyPress = true;
                        return;

                    case Keys.Escape:
                        pcForm.Visible = false;
                        CancelKeyPress = true;
                        return;
                }
                return;
            }


            // ショートカット処理を実施
            if (parent.ShortCut != null)
            {
                var info = parent.ShortCut.ProcessKey(
                    ShortCutKey.enmCategory.StepEditor,
                    e.KeyData);

                if (info != null)
                {
                    ExecuteShortcut(info);
                    e.Handled = true;
                    return;
                }
            }

        }


        public void HandleKeyPress(char keyChar)
        {
            if (CancelKeyPress) { CancelKeyPress = false; return; }

            CommitKeyPattern keyPattern = CommitKeyPattern.OtherKey;
            if (keyChar == '\r') keyPattern = CommitKeyPattern.EnterKey;

            if (inputState == InputState.None)
            {
                HandleKeyPressNone(keyChar, keyPattern);
            }
            else
            {
                HandleKeyPressEditEvent(keyChar, keyPattern);
            }
        }

        private void HandleKeyPressNone(char keyChar, CommitKeyPattern keyPattern)
        {

            // KeyDownEvent で処理されるキーは弾く
            if (keyChar == '\b' // BackSpace
                || keyChar == '\r' // Enter
                || keyChar == '\u001b' // Escape
                ) return;

            MIDIEvent activeEvent;
            MdlEvent mdlActiveEvent;
            if (parent.OverwriteMode)
            {
                activeEvent = parent.cursor.EventNode.Value;
                mdlActiveEvent = parent.eventManager.GetModel(activeEvent.Type);
                // SysEx の ST 欄は、数値以外のキーでは編集状態に入らない
                if (activeEvent is MIDISysExEvent
                    && mdlActiveEvent.AdjustCursorPosition(parent.cursor.Position) == 2
                    && !char.IsDigit(keyChar))
                {
                    WinApi.Beep();
                    return;
                }
                // 上書きキャンセル操作向けにイベントのバックアップを取る
                parent.backupEvent = activeEvent.Clone();
                lastKeyChar = keyChar;
                if (!mdlActiveEvent.BeginEdit(activeEvent, parent.cursor, this))
                {
                    WinApi.Beep();
                    return;
                }
            }
            else
            {
                if (!TryDetermineEventType(keyChar, out activeEvent))
                {
                    WinApi.Beep();
                    return;
                }

                InsertEvent(activeEvent);
                inputState = InputState.EditEvent;
            }

            UpdateActiveEvent(activeEvent, keyChar, keyPattern);
        }

        private void HandleKeyPressEditEvent(char keyChar, CommitKeyPattern keyPattern)
        {
            MIDIEvent activeEvent = parent.cursor.EventNode.Value;

            UpdateActiveEvent(activeEvent, keyChar, keyPattern);

            if (!activeEvent.editing)
            {
                CommitAndAdvanceCursor(activeEvent);
                inputState = InputState.None;
            }
        }

        private void CommitAndAdvanceCursor(MIDIEvent activeEvent)
        {
            if (parent.cursor.EventNode.Next == null)
                return;

            var startNode = parent.eventManager.FindStartNodeForAdjust(
                parent.cursor.EventNode
            );

            parent.eventManager.AdjustMeasureAndStepInCurrentEvent(
                startNode,
                parent.cursor.EventNode.Value.Type
            );

            parent.ScreenUpdate();
        }


        private void BeginShiftSelectionIfNeeded(bool shift, bool ctrl)
        {
            if (!shift)
            {
                if (!ctrl) parent.cursor.ClearSelection();
                return;
            }

            if (parent.cursor.SelectionStart < 0)
            {
                parent.cursor.SelectionStart = parent.cursor.Index;
                parent.cursor.SelectionEnd = parent.cursor.Index;
            }
        }

        private void UpdateShiftSelection(bool shift)
        {
            if (!shift) return;

            if (parent.cursor.SelectionStart >= 0)
            {
                parent.cursor.SelectionEnd = parent.cursor.Index;
            }
        }

        private void ToggleCtrlSelection(bool ctrl)
        {
            if (!ctrl) return;

            int row = parent.cursor.Index;

            if (parent.cursor.MultiSelectIndices.Contains(row))
                parent.cursor.MultiSelectIndices.Remove(row);
            else
                parent.cursor.MultiSelectIndices.Add(row);
        }


        private void MoveCursorRight()
        {
            if (parent.cursor.EventNode.Value is MIDIMemoEvent me)
            {
                MdlMemoEvent mme = (MdlMemoEvent)parent.eventManager.GetModel(me.Type);
                if (mme.MoveCursorRight(this, me, parent, inputState)) return;
            }

            if (parent.cursor.EventNode.Value is MIDIMarkerEvent mrk)
            {
                MdlMarkerEvent mmrk = (MdlMarkerEvent)parent.eventManager.GetModel(mrk.Type);
                if (mmrk.MoveCursorRight(this, mrk, parent, inputState)) return;
            }

            if (parent.cursor.EventNode.Value is MIDIExtCmdEvent xc
                && parent.eventManager.mdlExtCmdEvent.MoveCaret(this, xc, parent, 1)) return;

            if (inputState == InputState.EditEvent)
            {
                if (parent.cursor.Position == 4)
                {
                    CommitActiveEvent(parent.cursor.EventNode.Value, CommitKeyPattern.RightKey);
                    if (!parent.OverwriteMode) parent.cursor.Position = 0;
                }
                else
                {
                    CommitActiveEvent(parent.cursor.EventNode.Value, CommitKeyPattern.RightKey);
                    inputState = InputState.EditEvent;
                }
                parent.ScreenUpdate();
                return;
            }

            MdlEvent m = parent.eventManager.GetModel(parent.cursor.EventNode.Value.Type);
            parent.cursor.Position = m.AdjustCursorPosition(parent.cursor.Position);
            if (parent.cursor.Position < 4)
            {
                parent.cursor.Position++;
                parent.cursor.Position = m.AdjustCursorPosition(parent.cursor.Position);
                parent.cursor.EventNode.Value.editVal =
                parent.cursor.EventNode.Value.virVal = m.GetVal(parent.cursor.EventNode.Value, parent.cursor);
                parent.ScreenUpdate();
            }
        }

        private void MoveCursorLeft()
        {
            if (parent.cursor.EventNode.Value is MIDIMemoEvent me)
            {
                MdlMemoEvent mme = (MdlMemoEvent)parent.eventManager.GetModel(me.Type);
                if (mme.MoveCursorLeft(this, me, parent, inputState)) return;
            }

            if (parent.cursor.EventNode.Value is MIDIMarkerEvent mrk)
            {
                MdlMarkerEvent mmrk = (MdlMarkerEvent)parent.eventManager.GetModel(mrk.Type);
                if (mmrk.MoveCursorLeft(this, mrk, parent, inputState)) return;
            }

            if (parent.cursor.EventNode.Value is MIDIExtCmdEvent xc
                && parent.eventManager.mdlExtCmdEvent.MoveCaret(this, xc, parent, -1)) return;

            MdlEvent m = parent.eventManager.GetModel(parent.cursor.EventNode.Value.Type);
            parent.cursor.Position = m.AdjustCursorPosition(parent.cursor.Position);
            if (parent.cursor.Position > 0)
            {
                parent.cursor.Position--;
                // PitchBendEvent のときは Position=4 → Position=2 に直接移動させる
                if (parent.cursor.EventNode.Value is MIDIPitchBendEvent) parent.cursor.Position = 2;
                parent.cursor.Position = m.AdjustCursorPosition(parent.cursor.Position);
                parent.cursor.EventNode.Value.editVal =
                parent.cursor.EventNode.Value.virVal = m.GetVal(parent.cursor.EventNode.Value, parent.cursor);
                parent.ScreenUpdate();
            }
        }

        private void MoveCursorDown()
        {
            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            if (inputState != InputState.None)
            {
                CommitActiveEvent(activeEvent, CommitKeyPattern.DownKey);
                if (parent.cursor.EventNode.Next == null)
                {
                    WinApi.Beep();
                    return;
                }
            }
            else
            {
                if (parent.cursor.EventNode.Next == null)
                {
                    WinApi.Beep();
                    return;
                }
                parent.cursor.Index++;
                parent.cursor.EventNode = parent.cursor.EventNode.Next;
            }
            parent.ScreenUpdate();
        }

        private void MoveCursorUp()
        {
            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            if (inputState != InputState.None)
            {
                CommitActiveEvent(activeEvent, CommitKeyPattern.UpKey);
                parent.ScreenUpdate();
                return;
            }

            if (parent.cursor.Index == 0)
            {
                WinApi.Beep();
                return;
            }
            parent.cursor.Index--;
            parent.cursor.EventNode = parent.cursor.EventNode.Previous;
            parent.ScreenUpdate();
        }

        private void MoveCursorToLastEvent()
        {
            //OtherKeyの場合はカーソルの移動制御は自分で行う

            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            if (inputState != InputState.None) CommitActiveEvent(activeEvent, CommitKeyPattern.OtherKey);

            // 最後のノードまで移動
            while (parent.cursor.EventNode.Next != null)
            {
                parent.cursor.EventNode = parent.cursor.EventNode.Next;
                parent.cursor.Index++;
            }

            parent.ScreenUpdate();
        }

        private void MoveCursorToFirstEvent()
        {
            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            if (inputState != InputState.None) CommitActiveEvent(activeEvent, CommitKeyPattern.OtherKey);

            while (parent.cursor.EventNode.Previous != null)
            {
                parent.cursor.EventNode = parent.cursor.EventNode.Previous;
                parent.cursor.Index--;
            }

            parent.ScreenUpdate();
        }

        private void MoveCursorNextMeasure()
        {
            //OtherKeyの場合はカーソルの移動制御は自分で行う

            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            if (inputState != InputState.None) CommitActiveEvent(activeEvent, CommitKeyPattern.OtherKey);

            if (parent.cursor.EventNode.Value.Type == MIDIEventType.MetaEndOfTrack)
            {
                WinApi.Beep();
                return;
            }

            if (parent.cursor.EventNode.Value.Type == MIDIEventType.SameMeas)
            {
                parent.cursor.Index++;
                parent.cursor.EventNode = parent.cursor.EventNode.Next;
                parent.ScreenUpdate();
                return;
            }

            parent.cursor.Index++;
            parent.cursor.EventNode = parent.cursor.EventNode.Next;

            while (parent.cursor.EventNode != null
                && parent.cursor.EventNode.Value.Type != MIDIEventType.BarLine
                && parent.cursor.EventNode.Value.Type != MIDIEventType.SameMeas
                && parent.cursor.EventNode.Value.Type != MIDIEventType.MetaEndOfTrack)
            {
                parent.cursor.Index++;
                parent.cursor.EventNode = parent.cursor.EventNode.Next;
            }

            if (parent.cursor.EventNode.Value.Type == MIDIEventType.BarLine)
            {
                parent.cursor.Index++;
                parent.cursor.EventNode = parent.cursor.EventNode.Next;
            }

            parent.ScreenUpdate();
        }

        private void MoveCursorTopMeasure()
        {
            //OtherKeyの場合はカーソルの移動制御は自分で行う

            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            if (inputState != InputState.None) CommitActiveEvent(activeEvent, CommitKeyPattern.OtherKey);
            if (parent.cursor.Index == 0)
            {
                WinApi.Beep();
                return;
            }

            if (parent.cursor.EventNode.Previous.Value.Type == MIDIEventType.SameMeas)
            {
                parent.cursor.Index--;
                parent.cursor.EventNode = parent.cursor.EventNode.Previous;
                parent.ScreenUpdate();
                return;
            }

            // カーソルがBarLineの直後にある場合、BarLineに移動する。但し、カーソルがBarLineにある場合は、前のBarLineに移動しない
            if (parent.cursor.EventNode.Previous.Value.Type == MIDIEventType.BarLine)
            {
                if (parent.cursor.EventNode.Value.Type != MIDIEventType.BarLine)
                {
                    parent.cursor.Index--;
                    parent.cursor.EventNode = parent.cursor.EventNode.Previous;
                }
            }

            // とりあえず前のイベントに移動する
            parent.cursor.Index--;
            parent.cursor.EventNode = parent.cursor.EventNode.Previous;

            // その後、BarLineかSameMeasかEndに到達するまで前のイベントに移動する
            while (parent.cursor.Index != 0
                && parent.cursor.EventNode.Value.Type != MIDIEventType.BarLine
                && parent.cursor.EventNode.Value.Type != MIDIEventType.SameMeas
                && parent.cursor.EventNode.Value.Type != MIDIEventType.MetaEndOfTrack)
            {
                parent.cursor.Index--;
                parent.cursor.EventNode = parent.cursor.EventNode.Previous;
            }

            // BarLineに到達した場合は、BarLineの次のイベントに移動する
            if (parent.cursor.EventNode.Value.Type == MIDIEventType.BarLine
                || parent.cursor.EventNode.Value.Type == MIDIEventType.SameMeas)
            {
                parent.cursor.Index++;
                parent.cursor.EventNode = parent.cursor.EventNode.Next;
                if (parent.cursor.EventNode.Value.Type == MIDIEventType.BarLine)
                {
                    parent.cursor.Index--;
                    parent.cursor.EventNode = parent.cursor.EventNode.Previous;
                }
            }

            parent.ScreenUpdate();
        }

        private void MoveCursorPageUp()
        {
            //OtherKeyの場合はカーソルの移動制御は自分で行う

            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            if (inputState != InputState.None) CommitActiveEvent(activeEvent, CommitKeyPattern.OtherKey);

            for (int i = 0; i < parent.VisibleRows; i++)
            {
                if (parent.cursor.EventNode.Previous == null)
                {
                    WinApi.Beep();
                    break;
                }
                parent.cursor.EventNode = parent.cursor.EventNode.Previous;
                parent.cursor.Index--;
            }

            parent.ScreenUpdate(parent.cursor.Index > 0 ? parent.cursor.Index - 1 : 0);
        }

        private void MoveCursorPageDown()
        {
            //OtherKeyの場合はカーソルの移動制御は自分で行う

            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            if (inputState != InputState.None) CommitActiveEvent(activeEvent, CommitKeyPattern.OtherKey);

            for (int i = 0; i < parent.VisibleRows; i++)
            {
                if (parent.cursor.EventNode.Next == null)
                {
                    WinApi.Beep();
                    break;
                }
                parent.cursor.EventNode = parent.cursor.EventNode.Next;
                parent.cursor.Index++;
            }

            parent.ScreenUpdate(parent.cursor.Index > 0 ? parent.cursor.Index - 1 : 0);
        }


        private bool TryDetermineEventType(char keyChar, out MIDIEvent ev)
        {
            // keyCharが数値だった場合、EventはNoteイベントになる
            if (char.IsDigit(keyChar))
            {
                ev = new MIDINoteEvent();
                ((MIDINoteEvent)ev).editing = true;
                parent.cursor.Position = 1;
                return true;
            }
            if ((keyChar >= 'a' && keyChar <= 'g')
                || (keyChar >= 'A' && keyChar <= 'G'))// note名を直接入力した場合
            {
                ev = new MIDINoteEvent();
                ((MIDINoteEvent)ev).editing = true;
                parent.cursor.Position = 0;
                return true;
            }

            ev = null;
            return false;
        }

        private void UpdateActiveEvent(MIDIEvent activeEvent, char keyChar, CommitKeyPattern keyPattern)
        {
            MdlEvent me = parent.eventManager.GetModel(activeEvent.Type);
            bool finished = me.UpdateActiveEvent(activeEvent, keyChar, keyPattern, parent.cursor);

            parent.ScreenUpdate();

            if (finished)
            {
                CommitActiveEvent(activeEvent, keyPattern);
                inputState = InputState.None;
            }
        }

        public void CommitActiveEvent(MIDIEvent activeEvent, CommitKeyPattern keyPattern)
        {
            MdlEvent me = parent.eventManager.GetModel(activeEvent.Type);
            me.Commit(activeEvent, parent.cursor, keyPattern);

            if (activeEvent is MIDIMemoEvent) ((MdlMemoEvent)me).memoBoxSwitch = false;
            if (activeEvent is MIDIMarkerEvent) ((MdlMarkerEvent)me).memoBoxSwitch = false;

            CommitAndAdvanceCursor(activeEvent);
            inputState = InputState.None;
            //Event入力確定
        }

        private void InsertEvent(MIDIEvent activeEvent)
        {
            parent.InsertEventAtCoursor(activeEvent);
        }

        private void DeleteEvent(MIDIEvent activeEvent)
        {
            MdlEvent me = parent.eventManager.GetModel(activeEvent.Type);
            if (me is MdlMemoEvent mme && mme.DeleteEvent(activeEvent, parent)) return;
            if (me is MdlMarkerEvent mre && mre.DeleteEvent(activeEvent, parent)) return;
            if (me is MdlExtCmdEvent mxc && mxc.DeleteChar(this, activeEvent, parent)) return;

            // ★ まず複数選択されているかチェック
            bool hasRangeSelection =
                parent.cursor.SelectionStart >= 0 &&
                parent.cursor.SelectionEnd >= 0 &&
                parent.cursor.SelectionStart != parent.cursor.SelectionEnd;

            bool hasMultiSelection =
                parent.cursor.MultiSelectIndices.Count > 0;

            if (inputState == InputState.None)
            {
                // ★ 複数選択削除
                if (hasRangeSelection || hasMultiSelection)
                {
                    parent.DeleteSelectedRows();
                    return;
                }

                if (!parent.OverwriteMode)
                {
                    parent.DeleteEventAtCoursor(activeEvent);
                    return;
                }
                else
                {
                    inputState = InputState.EditEvent;
                    activeEvent.editing = true;
                    activeEvent.editVal = activeEvent.virVal = me.GetVal(activeEvent, parent.cursor);
                }
            }

            UpdateActiveEvent(activeEvent, (char)0, CommitKeyPattern.OtherKey);

            if (!activeEvent.editing)
            {
                CommitAndAdvanceCursor(activeEvent);
                inputState = InputState.None;
            }
        }

        private void BackSpaceEvent(MIDIEvent activeEvent)
        {
            parent.BackSpaceEventAtCoursor(activeEvent);
        }

        private void EscapeEvent(MIDIEvent activeEvent)
        {
            if (inputState != InputState.EditEvent)
            {
                // 編集中ではないときにESCを押した場合は、終了系向けのFireExitEvent(外部イベント)を呼ぶ
                parent.FireExitEvent();
                return;
            }

            if (parent.OverwriteMode)
            {
                // 上書きモード時は、上書き前のイベントに戻す
                parent.RestoreEventAtCoursor(activeEvent);
                activeEvent.editing = false;

                MdlEvent me = parent.eventManager.GetModel(activeEvent.Type);
                if (activeEvent is MIDIMemoEvent) ((MdlMemoEvent)me).memoBoxSwitch = false;
                if (activeEvent is MIDIMarkerEvent) ((MdlMarkerEvent)me).memoBoxSwitch = false;
            }
            else
                // 挿入モード時は、挿入したイベントを消す
                parent.CancelEventAtCoursor(activeEvent);


            // 入力状態は"通常"に戻す
            inputState = InputState.None;
        }




        public void ExecuteShortcut(ShortCutKeyInfo info)
        {
            if (info == null) return;

            parent.DispStatus($"{info}:{info.displayName}");

            switch (info.func)
            {
                case ShortCutKey.enmContent.JumpPlay: scJumpPlay(); break;
                case ShortCutKey.enmContent.MeasPlay: scMeasPlay(); break;
                case ShortCutKey.enmContent.SpecialEvent: scSpecialEvent(); break;
                case ShortCutKey.enmContent.InsLoopStart: scInsertEvent(MIDIEventType.LoopStart); break;
                case ShortCutKey.enmContent.InsLoopEnd: scInsertEvent(MIDIEventType.LoopEnd); break;
                case ShortCutKey.enmContent.Cut: scCutEvent(); break;
                case ShortCutKey.enmContent.Copy: scCopyEvent(); break;
                case ShortCutKey.enmContent.Paste: scPasteEvent(); break;
                case ShortCutKey.enmContent.Undo: scUndoEvent(); break;
                case ShortCutKey.enmContent.Redo: scRedoEvent(); break;
                case ShortCutKey.enmContent.Escape: scEscapeEvent(); break;
                case ShortCutKey.enmContent.BackSpace: scBackSpaceEvent(); break;
                case ShortCutKey.enmContent.ModeChange: scModeChangeEvent(); break;
                case ShortCutKey.enmContent.DeleteEvent: scDeleteEvent(); break;
                case ShortCutKey.enmContent.Enter: scEnterEvent(); break;
                case ShortCutKey.enmContent.PageUp: scPageUp(); break;
                case ShortCutKey.enmContent.PageDown: scPageDown(); break;
                case ShortCutKey.enmContent.MoveTopMeas: scMoveTopMeas(); break;
                case ShortCutKey.enmContent.MoveNextMeas: scMoveNextMeas(); break;
                case ShortCutKey.enmContent.MoveFirstEvent: scMoveFirstEvent(); break;
                case ShortCutKey.enmContent.MoveLastEvent: scMoveLastEvent(); break;
                case ShortCutKey.enmContent.Left: scLeft(); break;
                case ShortCutKey.enmContent.Right: scRight(); break;
                case ShortCutKey.enmContent.Up: scUp(); break;
                case ShortCutKey.enmContent.Down: scDown(); break;
                case ShortCutKey.enmContent.SelectUp: scSelectUp(); break;
                case ShortCutKey.enmContent.SelectDown: scSelectDown(); break;
                case ShortCutKey.enmContent.KeepUp: scKeepUp(); break;
                case ShortCutKey.enmContent.KeepDown: scKeepDown(); break;

            }
        }

        private void scJumpPlay()
        {
            parent.ForceEndEditing();
            CancelKeyPress = true;
            parent.PlayMeasureorPoint(false);
        }

        private void scMeasPlay()
        {
            parent.ForceEndEditing();
            CancelKeyPress = true;
            parent.PlayMeasureorPoint(true);
        }

        private void scSpecialEvent()
        {
            if (inputState == InputState.EditEvent)
            {
                CommitActiveEvent(parent.cursor.EventNode.Value, CommitKeyPattern.OtherKey);
            }
            if (parent.OverwriteMode) parent.ToggleOverwriteMode();
            parent.ShowEventContextMenu();
            CancelKeyPress = true;
        }

        /// <summary>
        /// ショートカットキーからイベントを挿入する
        /// </summary>
        private void scInsertEvent(MIDIEventType type)
        {
            // コメントやマーカー、外部コマンドの入力中は、キーを文字として扱う
            if (inputState == InputState.EditEvent
                && (parent.cursor.EventNode.Value is MIDIMemoEvent or MIDIMarkerEvent
                    || (parent.cursor.EventNode.Value is MIDIExtCmdEvent
                        && parent.cursor.Position == MdlExtCmdEvent.TEXT_POSITION)))
                return;

            if (inputState == InputState.EditEvent)
                CommitActiveEvent(parent.cursor.EventNode.Value, CommitKeyPattern.OtherKey);

            // コンテキストメニューからの挿入と同じく、挿入モードで行う
            if (parent.OverwriteMode) parent.ToggleOverwriteMode();
            parent.InsertEvent(type);
            parent.ScreenUpdate();
            CancelKeyPress = true;
        }

        private void scCutEvent()
        {
            bool hasRangeSelection =
                parent.cursor.SelectionStart >= 0 &&
                parent.cursor.SelectionEnd >= 0 &&
                parent.cursor.SelectionStart != parent.cursor.SelectionEnd;

            bool hasMultiSelection =
                parent.cursor.MultiSelectIndices.Count > 0;

            if (hasRangeSelection || hasMultiSelection)
            {
                parent.CutSelectedRows();
            }
            else
            {
                parent.CutCurrentRow();
            }

            CancelKeyPress = true;
        }

        private void scCopyEvent()
        {
            bool hasRangeSelection =
                parent.cursor.SelectionStart >= 0 &&
                parent.cursor.SelectionEnd >= 0 &&
                parent.cursor.SelectionStart != parent.cursor.SelectionEnd;

            bool hasMultiSelection =
                parent.cursor.MultiSelectIndices.Count > 0;

            if (hasRangeSelection || hasMultiSelection)
            {
                parent.CopySelectedRows();
            }
            else
            {
                parent.CopyCurrentRow();
            }

            CancelKeyPress = true;
        }

        private void scPasteEvent()
        {
            parent.PasteToCurrentRow(); CancelKeyPress = true;
        }

        private void scUndoEvent()
        {
            parent.ForceEndEditing();   // ★ 編集モード強制終了
            parent.Undo();
            CancelKeyPress = true;
        }

        private void scRedoEvent()
        {
            parent.ForceEndEditing();   // ★ 編集モード強制終了
            parent.Redo();
            CancelKeyPress = true;
        }

        private void scEscapeEvent()
        {
            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            EscapeEvent(activeEvent);
        }

        private void scBackSpaceEvent()
        {
            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            if (inputState == InputState.None) BackSpaceEvent(activeEvent);
        }

        private void scModeChangeEvent()
        {
            // モード切替
            parent.ToggleOverwriteMode();
        }

        private void scDeleteEvent()
        {
            // ★ 通常時はイベント削除
            MIDIEvent activeEvent = parent.cursor.EventNode.Value;
            DeleteEvent(activeEvent);
        }

        private void scEnterEvent()
        {
            if (inputState != InputState.None) return;

            var sx = parent.cursor.EventNode.Value as MIDISysExEvent;

            // ★ SysExEvent の編集開始（上書きモード限定）
            if (sx != null && parent.OverwriteMode)
            {
                MdlSysExEvent me = (MdlSysExEvent)parent.eventManager.GetModel(sx.Type);
                me.BeginEditExternal(sx, parent.cursor, this);
                parent.ScreenUpdate();
                CancelKeyPress = true;   // Enter の通常動作をキャンセル
                return;
            }

            // ★ 通常の Enter 動作（次の行へ移動）
            MoveCursorDown();
        }

        private void scPageUp()
        {
            MoveCursorPageUp();
        }

        private void scPageDown()
        {
            MoveCursorPageDown();
        }

        private void scMoveTopMeas()
        {
            MoveCursorTopMeasure();
        }

        private void scMoveNextMeas()
        {
            MoveCursorNextMeasure();
        }

        private void scMoveFirstEvent()
        {
            MoveCursorToFirstEvent();
        }

        private void scMoveLastEvent()
        {
            MoveCursorToLastEvent();
        }

        private void scLeft()
        {
            MoveCursorLeft();
        }

        private void scRight()
        {
            MoveCursorRight();
        }

        private void scUp()
        {
            BeginShiftSelectionIfNeeded(false, false);
            MoveCursorUp();
            UpdateShiftSelection(false);
        }

        private void scDown()
        {
            BeginShiftSelectionIfNeeded(false, false);
            MoveCursorDown();
            UpdateShiftSelection(false);
        }

        private void scSelectUp()
        {
            BeginShiftSelectionIfNeeded(true, false);
            MoveCursorUp();
            UpdateShiftSelection(true);
        }

        private void scSelectDown()
        {
            BeginShiftSelectionIfNeeded(true, false);
            MoveCursorDown();
            UpdateShiftSelection(true);
        }

        private void scKeepUp()
        {
            BeginShiftSelectionIfNeeded(false, true);
            MoveCursorUp();
            UpdateShiftSelection(false);
        }

        private void scKeepDown()
        {
            BeginShiftSelectionIfNeeded(false, true);
            MoveCursorDown();
            UpdateShiftSelection(false);
        }

    }
}