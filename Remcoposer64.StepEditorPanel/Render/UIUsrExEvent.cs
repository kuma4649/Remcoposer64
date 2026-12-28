using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;

namespace Remcoposer64.StepEditorPanelControl.Render
{
    public class UIUsrExEvent : UIEvent
    {
        private static readonly FBColor MeasStepCursor = new(Color.Black, Color.White);
        private static readonly FBColor MeasStepNormal = new(Color.White, Color.Black);
        private static readonly FBColor MeasStepSelect = new(Color.Black, Color.Gray);
        private static readonly FBColor EventCursor = new(Color.Black, Color.White);
        private static readonly FBColor EventNormal = new(Color.Yellow, Color.Black);
        private static readonly FBColor EventSelect = new(Color.Black, Color.Gray);
        private static readonly FBColor EventCursorEdit = new(Color.Yellow, Color.Black);
        private static readonly FBColor EventCursorDefault = new(Color.Gray, Color.Black);
        private static readonly FBColor EventCursorReverse = new(Color.White, Color.Black);

        public UIUsrExEvent(DrawUtil drawUtil) : base(drawUtil)
        {
        }

        public override void DrawEvent(MIDIEvent ev, MdlEvent me, Point pos, ref int x, CursorInfo cursor, RowState state)
        {
            MIDIUsrExEvent ue = (MIDIUsrExEvent)ev;
            FBColor normal = state == RowState.Cursor ? EventCursor
                         : (state == RowState.Normal ? EventNormal : EventSelect);

            drawUtil.DrawCell(MdlUsrExEvent.GetLabel(ue.Type), ref pos, ref x, COL_NOTENAME, normal);

            x += 4;

            int editPos = cursor.Position < 3 ? 2 : cursor.Position;
            bool empty = ue.editing && string.IsNullOrWhiteSpace(ue.editVal);
            string val = empty ? ue.virVal : ue.editVal;
            FBColor editColor = empty ? EventCursorDefault : EventCursorEdit;
            FBColor CellColor(int field) => state == RowState.Cursor && editPos == field ? EventCursorReverse : normal;

            // ST
            if (ue.editing && editPos == 2)
                drawUtil.DrawCell(val, ref pos, ref x, COL_ST, editColor);
            else
                drawUtil.DrawCell(ue.editing || ue.ST != 0 || CellColor(2).Equals(EventCursorReverse) ? ue.ST.ToString() : "    ",
                    ref pos, ref x, COL_ST, ue.editing ? normal : CellColor(2));

            // GT
            if (ue.editing && editPos == 3)
                drawUtil.DrawCell(val, ref pos, ref x, COL_GT, editColor);
            else
                drawUtil.DrawCell(ue.GT.ToString(), ref pos, ref x, COL_GT, ue.editing ? normal : CellColor(3));

            // VEL
            if (ue.editing && editPos == 4)
                drawUtil.DrawCell(val, ref pos, ref x, COL_VEL, editColor);
            else
                drawUtil.DrawCell(ue.VEL.ToString(), ref pos, ref x, COL_VEL, ue.editing ? normal : CellColor(4));
        }

        public override FBColor GetMeasStepColors(RowState state)
        {
            return state == RowState.Cursor ? MeasStepCursor
                         : (state == RowState.Normal ? MeasStepNormal
                         : MeasStepSelect);
        }
    }
}
