using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;

namespace Remcoposer64.StepEditorPanelControl.Render
{
    public class UIMidiChEvent : UIEvent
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

        public UIMidiChEvent(DrawUtil drawUtil) : base(drawUtil)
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
            var ce = (MIDIMidiChEvent)ev;
            FBColor[] aryFb = state == RowState.Cursor ? [EventCursor, EventCursorEdit, EventCursorDefault, EventCursorReverse]
             : (state == RowState.Normal ? [EventNormal, EventCursorEdit, EventCursorDefault, EventCursorReverse]
             : [EventSelect, EventCursorEdit, EventCursorDefault, EventCursorReverse]);

            FBColor fbC = aryFb[3];

            drawUtil.DrawCell("MIDI CH", ref pos, ref x, COL_NOTENAME, aryFb[0]);

            x += 4;

            // 入力中の値
            bool empty = ce.editing && string.IsNullOrWhiteSpace(ce.editVal);
            string val = empty ? ce.virVal : ce.editVal;
            FBColor editColor = aryFb[empty ? 2 : 1];

            // ST
            if (ce.editing && cursor.Position < 3)
                drawUtil.DrawCell(val, ref pos, ref x, COL_ST, editColor);
            else if (state == RowState.Cursor && cursor.Position < 3)
                drawUtil.DrawCell(ce.ST.ToString(), ref pos, ref x, COL_ST, fbC);
            else
                drawUtil.DrawCell(ce.ST != 0 ? ce.ST.ToString() : "    ", ref pos, ref x, COL_ST, aryFb[0]);

            // Channel(GT)
            if (ce.editing && cursor.Position == 3)
                drawUtil.DrawCell(val, ref pos, ref x, COL_GT, editColor);
            else if (state == RowState.Cursor && cursor.Position == 3)
                drawUtil.DrawCell(ce.ChannelNumber.ToString(), ref pos, ref x, COL_GT, fbC);
            else
                drawUtil.DrawCell(ce.ChannelNumber.ToString(), ref pos, ref x, COL_GT, aryFb[0]);
        }
    }
}
