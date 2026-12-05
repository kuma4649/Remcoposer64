using Remcoposer64.Common;
using Remcoposer64.UndoRedoManager;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class TreeAddFolderCommand : ICommand
    {
        public TreeNode CreatedNode { get; private set; }

        private readonly SysExFolder parentFolder;
        private readonly TreeNode parentNode;
        private readonly SysExFolder folder;

        public TreeAddFolderCommand(
            SysExFolder parentFolder,
            TreeNode parentNode,
            SysExFolder folder)
        {
            this.parentFolder = parentFolder;
            this.parentNode = parentNode;
            this.folder = folder;
        }

        public void Execute()
        {
            parentFolder.Folders.Add(folder);

            if (CreatedNode == null)
            {
                CreatedNode = parentNode.Nodes.Add(folder.Name);
                CreatedNode.Tag = folder;
            }
            else
            {
                parentNode.Nodes.Add(CreatedNode);
            }
        }

        public void Unexecute()
        {
            parentFolder.Folders.Remove(folder);
            CreatedNode.Remove();
        }
    }
}