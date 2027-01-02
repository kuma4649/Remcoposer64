using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl.Model;

namespace Remcoposer64.StepEditorPanelControl.Render
{
    public class UIExtCmdEvent : UIEvent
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

        public UIExtCmdEvent(DrawUtil drawUtil) : base(drawUtil)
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
            var ee = (MIDIExtCmdEvent)ev;
            var mee = (MdlExtCmdEvent)me;
            FBColor normal = state == RowState.Cursor ? EventCursor
                         : (state == RowState.Normal ? EventNormal : EventSelect);
            int position = mee.AdjustCursorPosition(cursor.Position);

            drawUtil.DrawCell("ExtCmd", ref pos, ref x, COL_NOTENAME, normal);

            x += 4;

            // 入力中の値 (ST と種類)
            bool empty = ee.editing && string.IsNullOrWhiteSpace(ee.editVal);
            string val = empty ? ee.virVal : ee.editVal;
            FBColor editColor = empty ? EventCursorDefault : EventCursorEdit;

            // ST
            if (ee.editing && position == 2)
                drawUtil.DrawCell(val, ref pos, ref x, COL_ST, editColor);
            else if (state == RowState.Cursor && position == 2)
                drawUtil.DrawCell(ee.ST.ToString(), ref pos, ref x, COL_ST, EventCursorReverse);
            else
                drawUtil.DrawCell(ee.ST != 0 ? ee.ST.ToString() : "    ", ref pos, ref x, COL_ST, normal);

            // 種類 (GT)
            string kind = MIDIExtCmdEvent.GetKindName(ee.Kind);
            if (ee.editing && position == 3)
                drawUtil.DrawCell(empty ? kind : val, ref pos, ref x, COL_GT, editColor);
            else if (state == RowState.Cursor && position == 3)
                drawUtil.DrawCell(kind, ref pos, ref x, COL_GT, EventCursorReverse);
            else
                drawUtil.DrawCell(kind, ref pos, ref x, COL_GT, normal);

            // コマンド文字列 (VEL の列から左詰め)
            string text = ee.Command ?? "";
            // pos.X は行の左端なので、列の位置 (x 文字分) を足す。GT との間は1文字分あける
            int textX = pos.X + (x + 1) * drawUtil.charWidth;
            mee.TextDrawX = textX;
            mee.TextDrawY = pos.Y;

            if (ee.editing && position == MdlExtCmdEvent.TEXT_POSITION)
            {
                DrawEditingText(mee, text, textX, pos.Y);
            }
            else if (state == RowState.Cursor && position == MdlExtCmdEvent.TEXT_POSITION)
            {
                var textPos = new Point(textX, pos.Y);
                drawUtil.DrawStringOSFont(text.Length > 0 ? text : "    ", ref textPos, EventCursorReverse.Fore, EventCursorReverse.Back);
            }
            else if (text.Length > 0)
            {
                var textPos = new Point(textX, pos.Y);
                drawUtil.DrawStringOSFont(text, ref textPos, normal.Fore, normal.Back);
            }
        }

        private void DrawEditingText(MdlExtCmdEvent mee, string text, int textX, int y)
        {
            int caret = Math.Clamp(mee.CaretIndex, 0, text.Length);
            string left = text.Substring(0, caret);
            string right = text.Substring(caret);
            string composition = mee.Composition ?? "";

            // 白い行の上でもキャレットが見えるように、後ろに黒い余白を付ける (空のときは入力欄として4文字分)
            right += text.Length == 0 && composition.Length == 0 ? "    " : " ";

            var posLeft = new Point(textX, y);
            drawUtil.DrawStringOSFont(left, ref posLeft, EventCursorEdit.Fore, EventCursorEdit.Back);

            // 変換中の文字
            int compX = textX + drawUtil.MeasureStringOSFont(left);
            int compWidth = 0;
            if (composition.Length > 0)
            {
                var posComp = new Point(compX, y);
                drawUtil.DrawStringOSFont(composition, ref posComp, EventCursorEdit.Fore, EventCursorEdit.Back);
                compWidth = drawUtil.MeasureStringOSFont(composition);
                drawUtil.FillRectangle(compX, y + drawUtil.lineHeight - 2, compWidth, 2, EventCursorEdit.Fore);
            }

            var posRight = new Point(compX + compWidth, y);
            drawUtil.DrawStringOSFont(right, ref posRight, EventCursorEdit.Fore, EventCursorEdit.Back);

            // キャレット
            int compCaret = Math.Clamp(mee.IMECursorPos, 0, composition.Length);
            int caretX = compX + drawUtil.MeasureStringOSFont(composition.Substring(0, compCaret));
            drawUtil.FillRectangle(caretX, y, 1, drawUtil.lineHeight, Color.White);
        }
    }
}
