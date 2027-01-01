using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;

namespace Remcoposer64.StepEditorPanelControl.Render
{
    public class UIKeyScanEvent : UIEvent
    {
        private static readonly FBColor MeasStepCursor = new(Color.Black, Color.White);
        private static readonly FBColor MeasStepNormal = new(Color.White, Color.Black);
        private static readonly FBColor MeasStepSelect = new(Color.Black, Color.Gray);
        private static readonly FBColor EventCursor = new(Color.Black, Color.White);
        private static readonly FBColor EventNormal = new(Color.LightGreen, Color.Black);
        private static readonly FBColor EventSelect = new(Color.Black, Color.Gray);
        private static readonly FBColor EventCursorEdit = new(Color.Yellow, Color.Black);
        private static readonly FBColor EventCursorDefault = new(Color.Gray, Color.Black);
        private static readonly FBColor EventCursorReverse = new(Color.White, Color.Black);

        public UIKeyScanEvent(DrawUtil drawUtil) : base(drawUtil)
        {
        }

        public override FBColor GetMeasStepColors(RowState state)
        {
            return state == RowState.Cursor ? MeasStepCursor
                         : (state == RowState.Normal ? MeasStepNormal
                         : MeasStepSelect);
        }

        public override void DrawEvent(MIDIEvent ev, MdlEvent me, Point pos, ref int x, CursorInfo cursor, RowState state)
        {
            var ke = (MIDIKeyScanEvent)ev;
            FBColor normal = state == RowState.Cursor ? EventCursor
                         : (state == RowState.Normal ? EventNormal : EventSelect);

            drawUtil.DrawCell("KeyScan", ref pos, ref x, COL_NOTENAME, normal);

            x += 4;

            // 入力中の値
            bool empty = ke.editing && string.IsNullOrWhiteSpace(ke.editVal);
            string val = empty ? ke.virVal : ke.editVal;
            FBColor editColor = empty ? EventCursorDefault : EventCursorEdit;

            // ST
            if (ke.editing && cursor.Position < 3)
                drawUtil.DrawCell(val, ref pos, ref x, COL_ST, editColor);
            else if (state == RowState.Cursor && cursor.Position < 3)
                drawUtil.DrawCell(ke.ST.ToString(), ref pos, ref x, COL_ST, EventCursorReverse);
            else
                drawUtil.DrawCell(ke.ST != 0 ? ke.ST.ToString() : "    ", ref pos, ref x, COL_ST, normal);

            // 操作の番号 (GT)
            if (ke.editing && cursor.Position == 3)
                drawUtil.DrawCell(val, ref pos, ref x, COL_GT, editColor);
            else if (state == RowState.Cursor && cursor.Position == 3)
                drawUtil.DrawCell(ke.KeyCode.ToString(), ref pos, ref x, COL_GT, EventCursorReverse);
            else
                drawUtil.DrawCell(ke.KeyCode.ToString(), ref pos, ref x, COL_GT, normal);

            // 操作の名前 (VEL の列から左詰め)
            string name = MIDIKeyScanEvent.GetActionName(ke.KeyCode);
            if (name.Length > 0)
                drawUtil.DrawCell(" " + name, ref pos, ref x, COL_VEL, normal, false);
        }
    }
}
