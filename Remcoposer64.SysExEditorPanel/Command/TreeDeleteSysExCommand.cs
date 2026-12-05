using Remcoposer64.Common;
using Remcoposer64.UndoRedoManager;
using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class TreeDeleteSysExCommand : ICommand
    {
        private readonly SysExFolder folder;
        private readonly TreeNode folderNode;

        private readonly SysExItem item;
        private readonly TreeNode node;

        private readonly int index;

        public TreeDeleteSysExCommand(
            SysExFolder folder,
            TreeNode folderNode,
            SysExItem item,
            TreeNode node)
        {
            this.folder = folder;
            this.folderNode = folderNode;

            this.item = item;
            this.node = node;

            index =
                folder.Items.IndexOf(item);
        }

        public void Execute()
        {
            folder.Items.Remove(item);
            node.Remove();
        }

        public void Unexecute()
        {
            folder.Items.Insert(index, item);

            folderNode.Nodes.Insert(
                index,
                node);
        }
    }
}
