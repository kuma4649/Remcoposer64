using Remcoposer64.Common;
using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class TreeDeleteFolderCommand : ICommand
    {
        private readonly SysExFolder parentFolder;
        private readonly TreeNode parentNode;

        private readonly SysExFolder folder;
        private readonly TreeNode node;

        private readonly int index;

        public TreeDeleteFolderCommand(
            SysExFolder parentFolder,
            TreeNode parentNode,
            SysExFolder folder,
            TreeNode node)
        {
            this.parentFolder = parentFolder;
            this.parentNode = parentNode;

            this.folder = folder;
            this.node = node;

            index =
                parentFolder.Folders.IndexOf(folder);
        }

        public void Execute()
        {
            parentFolder.Folders.Remove(folder);
            node.Remove();
        }

        public void Unexecute()
        {
            parentFolder.Folders.Insert(
                index,
                folder);

            parentNode.Nodes.Insert(
                index,
                node);
        }
    }
}