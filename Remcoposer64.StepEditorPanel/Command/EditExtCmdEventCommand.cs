using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;
using Remcoposer64.UndoRedoManager;
using static Remcoposer64.StepEditorPanelControl.Keyboard;

namespace Remcoposer64.StepEditorPanelControl.Command
{
    /// <summary>
    /// 外部コマンドの ST(2) / 種類(3) / 文字列(4) の変更
    /// </summary>
    public class EditExtCmdEventCommand : ICommand
    {
        private EventManager eventManager;
        private StepEditorPanel panel;

        private int rowIndex;
        private int position;
        private (int ST, int Kind, string Command) oldValue;
        private (int ST, int Kind, string Command) newValue;
        private int newCursorIndex;
        private int newCursorPos;
        private bool newEditing;

        public EditExtCmdEventCommand(
            EventManager eventManager,
            StepEditorPanel panel,
            int rowIndex,
            int position,
            (int ST, int Kind, string Command) oldValue,
            (int ST, int Kind, string Command) newValue,
            int newCursorIndex,
            int newCursorPos,
            bool newEditing)
        {
            this.eventManager = eventManager;
            this.panel = panel;
            this.rowIndex = rowIndex;
            this.position = position;
            this.oldValue = oldValue;
            this.newValue = newValue;
            this.newCursorIndex = newCursorIndex;
            this.newCursorPos = newCursorPos;
            this.newEditing = newEditing;
        }

        public void Execute()
        {
            var ev = eventManager.GetEventAt(rowIndex) as MIDIExtCmdEvent;
            if (ev == null) return;

            Apply(ev, newValue);

            ev.editing = newEditing;
            if (newEditing)
                ((MdlExtCmdEvent)eventManager.GetModel(ev.Type)).BeginField(ev, newCursorPos);

            panel.keyb.inputState = newEditing ? InputState.EditEvent : InputState.None;
            MoveCursor(newCursorIndex, newCursorPos);
        }

        public void Unexecute()
        {
            var ev = eventManager.GetEventAt(rowIndex) as MIDIExtCmdEvent;
            if (ev == null) return;

            Apply(ev, oldValue);

            // 編集開始時と同じ状態に戻す
            ev.editing = true;
            panel.keyb.inputState = InputState.EditEvent;
            eventManager.parent.backupEvent = ev.Clone();
            eventManager.parent.backupEvent.editing = false;
            ((MdlExtCmdEvent)eventManager.GetModel(ev.Type)).BeginField(ev, position);

            MoveCursor(rowIndex, position);
        }

        private static void Apply(MIDIExtCmdEvent ev, (int ST, int Kind, string Command) value)
        {
            ev.ST = value.ST;
            ev.Kind = value.Kind;
            ev.Command = value.Command;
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
            return $"EditExtCmdEventCommand: Row={rowIndex}, Pos={position}, Old={oldValue}, New={newValue}";
        }
    }
}
