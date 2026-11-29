using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class SysExBackSpaceCommand : ICommand
    {
        private readonly pnlData panel;
        private readonly CursorInfo cursor;

        private readonly byte[] oldData;
        private readonly byte[] newData;

        private readonly int oldCursorIndex;
        private readonly int newCursorIndex;

        public SysExBackSpaceCommand(
            pnlData panel,
            CursorInfo cursor,
            int index)
        {
            this.panel = panel;
            this.cursor = cursor;

            oldData = (byte[])panel.Data.Clone();

            List<byte> lst = panel.Data.ToList();
            lst.RemoveAt(index - 1);

            newData = lst.ToArray();

            oldCursorIndex = index;
            newCursorIndex = index - 1;
        }

        public bool CanExecute(object? parameter)
        {
            return true;
        }

        public event EventHandler? CanExecuteChanged;

        public void Execute()
        {
            panel.Data = (byte[])newData.Clone();
            cursor.Index = newCursorIndex;
        }

        public void Unexecute()
        {
            panel.Data = (byte[])oldData.Clone();
            cursor.Index = oldCursorIndex;
        }

        public override string ToString()
        {
            return $"BackSpace {oldCursorIndex:X4}";
        }
    }
}