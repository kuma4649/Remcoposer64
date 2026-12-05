using Remcoposer64.Common;
using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class TreeRenameFolderCommand : ICommand
    {
        private readonly SysExFolder folder;
        private readonly TreeNode node;

        private readonly string oldName;
        private readonly string newName;

        public TreeRenameFolderCommand(
            SysExFolder folder,
            TreeNode node,
            string oldName,
            string newName)
        {
            this.folder = folder;
            this.node = node;

            this.oldName = oldName;
            this.newName = newName;
        }

        public void Execute()
        {
            if (folder.Name != newName)
                folder.Name = newName;

            if (node.Text != newName)
                node.Text = newName;
        }

        public void Unexecute()
        {
            if (folder.Name != oldName)
                folder.Name = oldName;

            if (node.Text != oldName)
                node.Text = oldName;
        }
    }
}