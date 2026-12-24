using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanelControl;
using Remcoposer64.StepEditorPanelControl.Model;
using Remcoposer64.StepEditorPanelControl.Render;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Remcoposer64.StepEditorPanelControl.Render
{
    public class UIRolandDeviceEvent : UIEvent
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

        public UIRolandDeviceEvent(DrawUtil drawUtil) : base(drawUtil)
        {
        }

        public override void DrawEvent(MIDIEvent ev, MdlEvent me, Point pos, ref int x, CursorInfo cursor, RowState state)
        {
            MIDIRolandDeviceEvent de = (MIDIRolandDeviceEvent)ev;
            FBColor[] aryFb = state == RowState.Cursor ? [EventCursor, EventCursorEdit, EventCursorDefault, EventCursorReverse]
                         : (state == RowState.Normal ? [EventNormal, EventCursorEdit, EventCursorDefault, EventCursorReverse]
                         : [EventSelect, EventCursorEdit, EventCursorDefault, EventCursorReverse]);

            if (de.editing)
            {
                FBColor fbC = aryFb[1];
                string val = de.editVal;
                if (string.IsNullOrWhiteSpace(de.editVal))
                {
                    val = de.virVal;
                    fbC = aryFb[2];
                }
                // Rol Dev
                drawUtil.DrawCell("Rol Dev#", ref pos, ref x, COL_NOTENAME, aryFb[0]);
                x += 4;
                // ST
                if (cursor.Position < 3)
                    drawUtil.DrawCell(val, ref pos, ref x, COL_ST, fbC);
                else
                    drawUtil.DrawCell(de.ST.ToString(), ref pos, ref x, COL_ST, aryFb[0]);
                // GT
                if (cursor.Position == 3)
                    drawUtil.DrawCell(val, ref pos, ref x, COL_GT, fbC);
                else
                    drawUtil.DrawCell(de.RolandDev_gt.ToString(), ref pos, ref x, COL_GT, aryFb[0]);
                // Vel
                if (cursor.Position == 4)
                    drawUtil.DrawCell(val, ref pos, ref x, COL_VEL, fbC);
                else
                    drawUtil.DrawCell(de.RolandDev_vel.ToString(), ref pos, ref x, COL_VEL, aryFb[0]);
            }
            else
            {
                FBColor fbC = aryFb[3];

                drawUtil.DrawCell("Rol Dev#", ref pos, ref x, COL_NOTENAME, aryFb[0]);

                x += 4;

                if (state == RowState.Cursor && cursor.Position < 3)
                    drawUtil.DrawCell(de.ST.ToString(), ref pos, ref x, COL_ST, fbC);
                else
                    drawUtil.DrawCell(de.ST != 0 ? de.ST.ToString() : "    ", ref pos, ref x, COL_ST, aryFb[0]);

                if (state == RowState.Cursor && cursor.Position == 3)
                    drawUtil.DrawCell(de.RolandDev_gt.ToString(), ref pos, ref x, COL_GT, fbC);
                else
                    drawUtil.DrawCell(de.RolandDev_gt.ToString(), ref pos, ref x, COL_GT, aryFb[0]);

                if (state == RowState.Cursor && cursor.Position == 4)
                    drawUtil.DrawCell(de.RolandDev_vel.ToString(), ref pos, ref x, COL_VEL, fbC);
                else
                    drawUtil.DrawCell(de.RolandDev_vel.ToString(), ref pos, ref x, COL_VEL, aryFb[0]);
            }
        }

        public override FBColor GetMeasStepColors(RowState state)
        {
            return state == RowState.Cursor ? MeasStepCursor
                         : (state == RowState.Normal ? MeasStepNormal
                         : MeasStepSelect);
        }
    }
}
