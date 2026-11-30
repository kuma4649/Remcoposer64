using System;
using System.Collections.Generic;
using System.Text;
using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class SysExPasteCommand : ICommand
    {
        private readonly pnlData panel;
        private readonly CursorInfo cursor;

        private readonly byte[] oldData;
        private readonly byte[] newData;

        private readonly int oldCursorIndex;
        private readonly int newCursorIndex;

        public SysExPasteCommand(
            pnlData panel,
            CursorInfo cursor,
            byte[] pasteData)
        {
            this.panel = panel;
            this.cursor = cursor;

            oldData =
                (byte[])panel.Data.Clone();

            oldCursorIndex =
                cursor.Index;

            List<byte> lst =
                panel.Data.ToList();

            int insertPos;

            if (cursor.HasSelection)
            {
                insertPos =
                    cursor.SelectionMin;

                int end =
                    Math.Min(
                        cursor.SelectionMax,
                        panel.Data.Length - 1);

                lst.RemoveRange(
                    insertPos,
                    end - insertPos + 1);
            }
            else
            {
                insertPos =
                    cursor.Index;
            }

            lst.InsertRange(
                insertPos,
                pasteData);

            newData =
                lst.ToArray();

            newCursorIndex =
                insertPos + pasteData.Length;
        }

        public void Execute()
        {
            panel.Data =
                (byte[])newData.Clone();

            cursor.Index =
                newCursorIndex;

            cursor.ClearSelection();
        }

        public void Unexecute()
        {
            panel.Data =
                (byte[])oldData.Clone();

            cursor.Index =
                oldCursorIndex;

            cursor.ClearSelection();
        }
    }
}
