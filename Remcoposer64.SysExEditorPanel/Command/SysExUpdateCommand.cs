using Remcoposer64.Common;
using Remcoposer64.UndoRedoManager;
using System.IO.Packaging;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class SysExUpdateCommand : ICommand
    {
        private readonly TextBox tbName;
        private readonly pnlData pnlData;
        private readonly TreeNode treeNode;
        private readonly SysExItem targetItem;

        private readonly string oldName;
        private readonly byte[] oldData;

        private readonly string newName;
        private readonly byte[] newData;

        public SysExUpdateCommand(
             SysExItem targetItem,
            TextBox tbName,
            pnlData pnlData,
            TreeNode treeNode,
            string oldName,
            byte[] oldData,
            string newName,
            byte[] newData)
        {
            this.targetItem = targetItem;
            this.tbName = tbName;
            this.pnlData = pnlData;
            this.treeNode = treeNode;

            this.oldName = oldName;
            this.oldData = (byte[])oldData.Clone();

            this.newName = newName;
            this.newData = (byte[])newData.Clone();
        }

        public void Execute()
        {
            targetItem.Name = newName;
            targetItem.Data = (byte[])newData.Clone();

            tbName.Text = newName;
            pnlData.Data = (byte[])newData.Clone();

            if (treeNode != null)
                treeNode.Text = newName;
        }

        public void Unexecute()
        {
            targetItem.Name = oldName;
            targetItem.Data = (byte[])oldData.Clone();

            tbName.Text = oldName;
            pnlData.Data = (byte[])oldData.Clone();

            if (treeNode != null)
                treeNode.Text = oldName;

            pnlData.Invalidate();
        }
    }
}