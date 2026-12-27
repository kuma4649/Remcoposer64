using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;
using Remcoposer64.UndoRedoManager;
using static Remcoposer64.StepEditorPanelControl.Keyboard;

namespace Remcoposer64.StepEditorPanelControl.Command
{
    public class EditLoopEndEventCommand : ICommand
    {
        private EventManager eventManager;
        private StepEditorPanel panel;

        private int rowIndex;

        private int oldVal;
        private int newVal;

        private int oldCursorIndex;
        private int newCursorIndex;
        private int oldCursorPos;
        private int newCursorPos;

        private bool oldEditing;
        private bool newEditing;

        // Redo で入力欄を復元するため、初回実行時の内容を保持する
        private string redoEditVal;
        private string redoVirVal;

        public EditLoopEndEventCommand(
            EventManager eventManager,
            StepEditorPanel panel,
            int rowIndex,
            int oldVal,
            int oldCursorIndex,
            int oldCursorPos,
            bool oldEditing,
            int newVal,
            int newCursorIndex,
            int newCursorPos,
            bool newEditing)
        {
            this.eventManager = eventManager;
            this.panel = panel;
            this.rowIndex = rowIndex;
            this.oldVal = oldVal;
            this.newVal = newVal;
            this.oldCursorIndex = oldCursorIndex;
            this.newCursorIndex = newCursorIndex;
            this.oldCursorPos = oldCursorPos;
            this.newCursorPos = newCursorPos;
            this.oldEditing = oldEditing;
            this.newEditing = newEditing;
        }

        public void Execute()
        {
            var ev = eventManager.GetEventAt(rowIndex) as MIDILoopEndEvent;
            if (ev == null) return;

            ev.LoopCounter = newVal;

            ev.editing = newEditing;
            if (newEditing)
            {
                if (redoEditVal == null)
                {
                    redoEditVal = ev.editVal;
                    redoVirVal = ev.virVal;
                }
                else
                {
                    ev.editVal = redoEditVal;
                    ev.virVal = redoVirVal;
                }
            }

            panel.keyb.inputState = newEditing ? InputState.EditEvent : InputState.None;
            MoveCursor(newCursorIndex, newCursorPos);
        }

        public void Unexecute()
        {
            var ev = eventManager.GetEventAt(rowIndex) as MIDILoopEndEvent;
            if (ev == null) return;

            ev.LoopCounter = oldVal;
            ev.editing = oldEditing;

            panel.keyb.inputState = oldEditing ? InputState.EditEvent : InputState.None;
            if (oldEditing)
            {
                eventManager.parent.backupEvent = ev.Clone();
                eventManager.parent.backupEvent.editing = false;

                // 編集開始時と同じ状態に戻す
                ev.editVal = MdlLoopEndEvent.COUNTER_SPACE;
                ev.virVal = ev.LoopCounter.ToString().PadLeft(MdlLoopEndEvent.COUNTER_MAXLEN);
            }

            MoveCursor(oldCursorIndex, oldCursorPos);
        }

        private void MoveCursor(int index, int position)
        {
            panel.cursor.Index = index;
            panel.cursor.Position = position;
            panel.cursor.EventNode = eventManager.GetEventNodeAtIndex(index);

            var startNode = eventManager.FindStartNodeForAdjust(panel.cursor.EventNode);
            eventManager.AdjustMeasureAndStepInCurrentEvent(startNode, panel.cursor.EventNode.Value.Type);

            panel.RefreshView();
        }

        public override string ToString()
        {
            return $"EditLoopEndEventCommand: Row={rowIndex}, OldVal={oldVal}, NewVal={newVal}";
        }
    }
}
