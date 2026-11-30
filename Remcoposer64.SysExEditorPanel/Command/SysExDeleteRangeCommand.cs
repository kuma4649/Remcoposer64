using System;
using System.Collections.Generic;
using System.Text;
using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class SysExDeleteRangeCommand : ICommand
    {
        private readonly pnlData panel;
        private readonly CursorInfo cursor;

        private readonly int start;
        private readonly int end;

        private readonly byte[] oldData;
        private readonly byte[] newData;

        public SysExDeleteRangeCommand(
            pnlData panel,
            CursorInfo cursor,
            int start,
            int end)
        {
            this.panel = panel;
            this.cursor = cursor;

            this.start = start;
            this.end =
                Math.Min(
                    end,
                    panel.Data.Length - 1);

            oldData = (byte[])panel.Data.Clone();

            var lst = panel.Data.ToList();

            lst.RemoveRange(
                this.start,
                this.end - this.start + 1);

            newData = lst.ToArray();
        }

        public void Execute()
        {
            panel.Data = (byte[])newData.Clone();

            cursor.Index =
                Math.Min(
                    start,
                    panel.Data.Length);

            cursor.ClearSelection();
        }

        public void Unexecute()
        {
            panel.Data = (byte[])oldData.Clone();

            cursor.Index = start;

            cursor.ClearSelection();
        }
    }
}
