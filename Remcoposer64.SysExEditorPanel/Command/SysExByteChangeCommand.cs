using Remcoposer64.UndoRedoManager;
using System.Diagnostics;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class SysExByteChangeCommand : ICommand
    {
        private pnlData panel;
        private int index;
        private byte oldValue;
        private byte newValue;
        private CursorInfo cursor;

        private int oldCursorIndex;
        private int newCursorIndex;


        public SysExByteChangeCommand(
             pnlData panel,
            CursorInfo cursor,
            int index,
            byte oldValue,
            byte newValue,
            int oldCursorIndex,
            int newCursorIndex)
        {
            this.panel = panel;
            this.cursor = cursor;
            this.index = index;
            this.oldValue = oldValue;
            this.newValue = newValue;
            this.oldCursorIndex = oldCursorIndex;
            this.newCursorIndex = newCursorIndex;
        }

        public void Execute()
        {
            panel.Data[index] = newValue;
            cursor.Index = newCursorIndex;
        }

        public void Unexecute()
        {
            panel.Data[index] = oldValue;
            cursor.Index = oldCursorIndex;
            Debug.WriteLine("ByteChange Undo");
        }
    }
}
