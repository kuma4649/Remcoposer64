using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;
using Remcoposer64.UndoRedoManager;
using static Remcoposer64.StepEditorPanelControl.Keyboard;

namespace Remcoposer64.StepEditorPanelControl.Command
{
    /// <summary>
    /// KeyChange の値の変更
    /// </summary>
    public class EditKeyChangeEventCommand : ICommand
    {
        private EventManager eventManager;
        private StepEditorPanel panel;

        private int rowIndex;
        private int oldVal;
        private int newVal;
        private int newCursorIndex;
        private int newCursorPos;
        private bool newEditing;

        // Redo で入力欄を復元するため、初回実行時の内容を保持する
        private string redoEditVal;
        private string redoVirVal;

        public EditKeyChangeEventCommand(
            EventManager eventManager,
            StepEditorPanel panel,
            int rowIndex,
            int oldVal,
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
            this.newCursorIndex = newCursorIndex;
            this.newCursorPos = newCursorPos;
            this.newEditing = newEditing;
        }

        public void Execute()
        {
            var ev = eventManager.GetEventAt(rowIndex) as MIDIKeyChangeEvent;
            if (ev == null) return;

            ev.KeyValue = newVal;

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
            var ev = eventManager.GetEventAt(rowIndex) as MIDIKeyChangeEvent;
            if (ev == null) return;

            ev.KeyValue = oldVal;

            // 編集開始時と同じ状態に戻す
            ev.editing = true;
            panel.keyb.inputState = InputState.EditEvent;
            eventManager.parent.backupEvent = ev.Clone();
            eventManager.parent.backupEvent.editing = false;
            MdlKeyChangeEvent.BeginField(ev);

            MoveCursor(rowIndex, 2);
        }

        private void MoveCursor(int index, int pos)
        {
            panel.cursor.Index = index;
            panel.cursor.Position = pos;
            panel.cursor.EventNode = eventManager.GetEventNodeAtIndex(index);

            var startNode = eventManager.FindStartNodeForAdjust(panel.cursor.EventNode);
            eventManager.AdjustMeasureAndStepInCurrentEvent(startNode, panel.cursor.EventNode.Value.Type);

            panel.RefreshView();
        }

        public override string ToString()
        {
            return $"EditKeyChangeEventCommand: Row={rowIndex}, OldVal={oldVal}, NewVal={newVal}";
        }
    }
}
