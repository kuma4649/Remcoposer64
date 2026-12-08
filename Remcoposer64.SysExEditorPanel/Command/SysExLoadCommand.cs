using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class SysExLoadCommand : ICommand
    {
        private readonly TextBox tbName;
        private readonly pnlData pnlData;

        private readonly string oldName;
        private readonly byte[] oldData;

        private readonly string newName;
        private readonly byte[] newData;

        public SysExLoadCommand(
            TextBox tbName,
            pnlData pnlData,
            string oldName,
            byte[] oldData,
            string newName,
            byte[] newData)
        {
            this.tbName = tbName;
            this.pnlData = pnlData;

            this.oldName = oldName;
            this.oldData = (byte[])oldData.Clone();

            this.newName = newName;
            this.newData = (byte[])newData.Clone();
        }

        public void Execute()
        {
            tbName.Text = newName;
            pnlData.Data = (byte[])newData.Clone();

            pnlData.Invalidate();
        }

        public void Unexecute()
        {
            tbName.Text = oldName;
            pnlData.Data = (byte[])oldData.Clone();

            pnlData.Invalidate();
        }
    }
}