using Remcoposer64.ProjectData.Events;
using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.StepEditorPanelControl.Command
{
    /// <summary>
    /// SysExEditor で変更した SysEx の本体と名前
    /// </summary>
    public class EditSysExDataCommand : ICommand
    {
        private EventManager eventManager;
        private StepEditorPanel panel;
        private int rowIndex;
        private byte[] oldData;
        private string oldName;
        private byte[] newData;
        private string newName;

        public EditSysExDataCommand(
            EventManager eventManager,
            StepEditorPanel panel,
            int rowIndex,
            byte[] oldData,
            string oldName,
            byte[] newData,
            string newName)
        {
            this.eventManager = eventManager;
            this.panel = panel;
            this.rowIndex = rowIndex;
            this.oldData = oldData;
            this.oldName = oldName;
            this.newData = newData;
            this.newName = newName;
        }

        public void Execute() => Apply(newData, newName);

        public void Unexecute() => Apply(oldData, oldName);

        private void Apply(byte[] data, string name)
        {
            var ev = eventManager.GetEventAt(rowIndex) as MIDISysExEvent;
            if (ev == null) return;

            ev.Data = data;
            ev.Name = name;
            ev.editing = false;

            panel.keyb.inputState = Keyboard.InputState.None;
            panel.cursor.Index = rowIndex;
            panel.cursor.EventNode = eventManager.GetEventNodeAtIndex(rowIndex);

            panel.RefreshView();
        }

        public override string ToString()
        {
            return $"EditSysExDataCommand: Row={rowIndex}, Name={oldName} -> {newName}";
        }
    }
}
