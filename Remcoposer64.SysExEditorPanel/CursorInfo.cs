using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.SysExEditorPanel
{
    public class CursorInfo
    {
        public int Index = 0;
        public int SelectStart = -1;
        public int SelectEnd = -1;

        public bool HasSelection
            => SelectStart >= 0
            && SelectEnd >= 0
            && SelectStart != SelectEnd;

        public int SelectionMin => Math.Min(SelectStart, SelectEnd);

        public int SelectionMax => Math.Max(SelectStart, SelectEnd);

        public Point lcdDot;

        public bool isInsMode = false;
        public bool Editting = false;
        public byte OldValue = 0;

        public int InsertStartIndex;

        public byte[]? InsertOldData;


        public void ClearSelection()
        {
            SelectStart = -1;
            SelectEnd = -1;
        }

        //public int DataSelectionMax(byte[] data)
        //{
        //    return Math.Min(
        //        SelectionMax,
        //        data.Length - 1);
        //}
    }
}