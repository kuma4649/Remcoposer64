using Remcoposer64.Common;
using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class TreeRenameSysExCommand : ICommand
    {
        private readonly SysExItem item;
        private readonly TreeNode node;

        private readonly string oldName;
        private readonly string newName;

        public TreeRenameSysExCommand(
            SysExItem item,
            TreeNode node,
            string oldName,
            string newName)
        {
            this.item = item;
            this.node = node;

            this.oldName = oldName;
            this.newName = newName;
        }

        public void Execute()
        {
            if (item.Name != newName)
                item.Name = newName;

            if (node.Text != newName)
                node.Text = newName;
        }

        public void Unexecute()
        {
            if (item.Name != oldName)
                item.Name = oldName;

            if (node.Text != oldName)
                node.Text = oldName;
        }
    }
}
