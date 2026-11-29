using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class SysExDeleteCommand : ICommand
    {
        private pnlData panel;

        private byte[] oldData;
        private byte[] newData;

        public SysExDeleteCommand(
            pnlData panel,
            int index)
        {
            this.panel = panel;

            oldData =
                (byte[])panel.Data.Clone();

            List<byte> lst =
                panel.Data.ToList();

            if (index >= 0 && index < lst.Count)
            {
                lst.RemoveAt(index);
            }

            newData = lst.ToArray();
        }

        public bool CanExecute(
            object? parameter)
        {
            return true;
        }

        public event EventHandler? CanExecuteChanged;

        public void Execute()
        {
            panel.Data =
                (byte[])newData.Clone();
        }

        public void Unexecute()
        {
            panel.Data =
                (byte[])oldData.Clone();
        }

        public override string ToString()
        {
            return "Delete Byte";
        }
    }
}