using System;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;
using Remcoposer64.UndoRedoManager;
using static Remcoposer64.StepEditorPanelControl.Keyboard;

namespace Remcoposer64.StepEditorPanelControl.Command
{
    public class EditBankProgramCommand : ICommand
    {
        private EventManager eventManager;
        private StepEditorPanel panel;

        private int rowIndex;

        private object oldVal;
        private object newVal;

        private int oldCursorIndex;
        private int newCursorIndex;
        private int oldCursorPos;
        private int newCursorPos;

        private bool oldEditing;
        private bool newEditing;

        // Redo で入力欄を復元するため、初回実行時の内容を保持する
        private string redoEditVal;
        private string redoVirVal;

        public EditBankProgramCommand(
            EventManager eventManager,
            StepEditorPanel panel,
            int rowIndex,
            object oldVal,
            int oldCursorIndex,
            int oldCursorPos,
            bool oldEditing,
            object newVal,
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
            var ev = eventManager.GetEventAt(rowIndex) as MIDIBankProgramEvent;
            if (ev == null) return;

            ApplyValue(ev, oldCursorPos, newVal);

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

            panel.cursor.Index = newCursorIndex;
            panel.cursor.Position = newCursorPos;
            panel.cursor.EventNode = eventManager.GetEventNodeAtIndex(newCursorIndex);

            var startNode = eventManager.FindStartNodeForAdjust(panel.cursor.EventNode);
            eventManager.AdjustMeasureAndStepInCurrentEvent(
                startNode,
                panel.cursor.EventNode.Value.Type
            );

            panel.RefreshView();
        }

        public void Unexecute()
        {
            var ev = eventManager.GetEventAt(rowIndex) as MIDIBankProgramEvent;
            if (ev == null) return;

            ApplyValue(ev, oldCursorPos, oldVal);

            ev.editing = oldEditing;
            panel.keyb.inputState = oldEditing ? InputState.EditEvent : InputState.None;

            if (oldEditing)
            {
                eventManager.parent.backupEvent = ev.Clone();
                eventManager.parent.backupEvent.editing = false;
            }

            panel.cursor.Index = oldCursorIndex;
            panel.cursor.Position = oldCursorPos;
            panel.cursor.EventNode = eventManager.GetEventNodeAtIndex(oldCursorIndex);

            if (oldEditing)
            {
                switch (oldCursorPos)
                {
                    case 2:
                        ev.editVal = MdlBankProgramEvent.ST_SPACE;
                        ev.virVal = ev.ST.ToString().PadLeft(MdlBankProgramEvent.ST_MAXLEN);
                        break;

                    case 3:
                        ev.editVal = MdlBankProgramEvent.GT_SPACE;
                        ev.virVal = ev.ControlChange.ToString().PadLeft(MdlBankProgramEvent.GT_MAXLEN);
                        break;

                    case 4:
                        ev.editVal = MdlBankProgramEvent.VEL_SPACE;
                        ev.virVal = ev.ProgramNumber.ToString().PadLeft(MdlBankProgramEvent.VEL_MAXLEN);
                        break;
                }
            }

            var startNode = eventManager.FindStartNodeForAdjust(panel.cursor.EventNode);
            eventManager.AdjustMeasureAndStepInCurrentEvent(
                startNode,
                panel.cursor.EventNode.Value.Type
            );

            panel.RefreshView();
        }

        private void ApplyValue(MIDIBankProgramEvent ev, int pos, object value)
        {
            switch (pos)
            {
                case 2:
                    ev.ST = Convert.ToInt32(value);
                    break;

                case 3:
                    ev.ControlChange = Convert.ToByte(value);
                    break;

                case 4:
                    ev.ProgramNumber = Convert.ToByte(value);
                    break;

                default:
                    throw new InvalidOperationException("Unsupported BankProgramEvent value type");
            }
        }

        public override string ToString()
        {
            return $"EditBankProgramCommand: Row={rowIndex}, OldPos={oldCursorPos}, OldVal={oldVal}, NewPos={newCursorPos}, NewVal={newVal}";
        }
    }
}