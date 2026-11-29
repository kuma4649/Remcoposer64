using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class SysExByteChangeCommand : ICommand
    {
        private byte[] data;
        private int index;
        private byte oldValue;
        private byte newValue;
        private CursorInfo cursor;

        private int oldCursorIndex;
        private int newCursorIndex;


        public SysExByteChangeCommand(
            byte[] data,
            CursorInfo cursor,
            int index,
            byte oldValue,
            byte newValue,
            int oldCursorIndex,
            int newCursorIndex)
        {
            this.data = data;
            this.cursor = cursor;
            this.index = index;
            this.oldValue = oldValue;
            this.newValue = newValue;
            this.oldCursorIndex = oldCursorIndex;
            this.newCursorIndex = newCursorIndex;
        }

        public void Execute()
        {
            data[index] = newValue;
            cursor.Index = newCursorIndex;
        }

        public void Unexecute()
        {
            data[index] = oldValue;
            cursor.Index = oldCursorIndex;
        }
    }
}
