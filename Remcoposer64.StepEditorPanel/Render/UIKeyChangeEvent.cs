using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;

namespace Remcoposer64.StepEditorPanelControl.Render
{
    public class UIKeyChangeEvent : UIEvent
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

        public UIKeyChangeEvent(DrawUtil drawUtil) : base(drawUtil)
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
            var ke = (MIDIKeyChangeEvent)ev;
            FBColor normal = state == RowState.Cursor ? EventCursor
                         : (state == RowState.Normal ? EventNormal : EventSelect);

            drawUtil.DrawCell("Key Chg", ref pos, ref x, COL_NOTENAME, normal);

            x += 4;

            // 値 (ST の欄)
            if (ke.editing)
            {
                bool empty = string.IsNullOrWhiteSpace(ke.editVal);
                drawUtil.DrawCell(empty ? ke.virVal : ke.editVal, ref pos, ref x, COL_ST,
                    empty ? EventCursorDefault : EventCursorEdit);
            }
            else
            {
                drawUtil.DrawCell(ke.KeyValue.ToString(), ref pos, ref x, COL_ST,
                    state == RowState.Cursor ? EventCursorReverse : normal);
            }

            // 調の名前 (GT の列から左詰めで VEL の列まで使う)
            drawUtil.DrawCell(" " + MidiKeySignature.GetKeyNameFromValue(ke.KeyValue), ref pos, ref x, COL_GT, normal, false);
        }
    }
}
