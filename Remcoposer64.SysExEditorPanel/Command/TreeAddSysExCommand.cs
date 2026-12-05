using Remcoposer64.Common;
using Remcoposer64.UndoRedoManager;
using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class TreeAddSysExCommand : ICommand
    {
        public TreeNode CreatedNode { get; private set; }
        private readonly SysExFolder folder;
        private readonly TreeNode folderNode;
        private readonly SysExItem item;


        public TreeAddSysExCommand(
            SysExFolder folder,
            TreeNode folderNode,
            SysExItem item)
        {
            this.folder = folder;
            this.folderNode = folderNode;
            this.item = item;
        }

        public void Execute()
        {
            folder.Items.Add(item);

            if (CreatedNode == null)
            {
                CreatedNode =
                    folderNode.Nodes.Add(item.Name);

                CreatedNode.Tag = item;
            }
            else
            {
                folderNode.Nodes.Add(CreatedNode);
            }
        }

        public void Unexecute()
        {
            folder.Items.Remove(item);

            CreatedNode.Remove();
        }
    }
}
