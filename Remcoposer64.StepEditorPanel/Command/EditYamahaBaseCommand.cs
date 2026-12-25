using System;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;
using Remcoposer64.UndoRedoManager;
using static Remcoposer64.StepEditorPanelControl.Keyboard;

namespace Remcoposer64.StepEditorPanelControl.Command
{
    public class EditYamahaBaseCommand : ICommand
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

        public EditYamahaBaseCommand(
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
            var ev = eventManager.GetEventAt(rowIndex) as MIDIYamahaBaseEvent;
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
            eventManager.AdjustMeasureAndStepInCurrentEvent(startNode, panel.cursor.EventNode.Value.Type);

            panel.RefreshView();
        }

        public void Unexecute()
        {
            var ev = eventManager.GetEventAt(rowIndex) as MIDIYamahaBaseEvent;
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
                // 編集開始時と同じ状態に戻す
                switch (oldCursorPos)
                {
                    case 2: // ST
                        ev.editVal = MdlYamahaBaseEvent.ST_SPACE;
                        ev.virVal = ev.ST.ToString().PadLeft(MdlYamahaBaseEvent.ST_MAXLEN);
                        break;

                    case 3: // GT
                        ev.editVal = MdlYamahaBaseEvent.GT_SPACE;
                        ev.virVal = ev.YamahaBase_gt.ToString().PadLeft(MdlYamahaBaseEvent.GT_MAXLEN);
                        break;

                    case 4: // Velocity
                        ev.editVal = MdlYamahaBaseEvent.VEL_SPACE;
                        ev.virVal = ev.YamahaBase_vel.ToString().PadLeft(MdlYamahaBaseEvent.VEL_MAXLEN);
                        break;
                }
            }

            var startNode = eventManager.FindStartNodeForAdjust(panel.cursor.EventNode);
            eventManager.AdjustMeasureAndStepInCurrentEvent(startNode, panel.cursor.EventNode.Value.Type);

            panel.RefreshView();
        }

        private void ApplyValue(MIDIYamahaBaseEvent ev, int pos, object value)
        {
            switch (pos)
            {
                case 2: // ST
                    ev.ST = Convert.ToInt32(value);
                    break;

                case 3: // GT
                    ev.YamahaBase_gt = Convert.ToByte(value);
                    break;

                case 4: // Velocity
                    ev.YamahaBase_vel = Convert.ToByte(value);
                    break;

                default:
                    throw new InvalidOperationException("Unsupported YamahaBaseEvent value type");
            }
        }

        public override string ToString()
        {
            return $"EditYamahaBaseCommand: Row={rowIndex}, OldPos={oldCursorPos}, OldVal={oldVal}, NewPos={newCursorPos}, NewVal={newVal}";
        }
    }
}
