using Remcoposer64.UndoRedoManager;
using System.Diagnostics;

namespace Remcoposer64.SysExEditorPanel.Command
{
    public class SysExInsertCommand : ICommand
    {
        private readonly pnlData panel;
        private readonly CursorInfo cursor;

        private readonly int insertIndex;

        private readonly byte[] oldData;
        private readonly byte[] newData;

        public SysExInsertCommand(
            pnlData panel,
            CursorInfo cursor,
            int insertIndex,
            byte[] oldData,
            byte[] newData)
        {
            this.panel = panel;
            this.cursor = cursor;

            this.insertIndex = insertIndex;

            this.oldData = (byte[])oldData.Clone();
            this.newData = (byte[])newData.Clone();
        }

        public void Execute()
        {
            panel.Data = (byte[])newData.Clone();

            // 挿入したデータ上にカーソルを置く
            cursor.Index = insertIndex + 1;

            Debug.WriteLine($"Insert Execute {cursor.Index}");
        }

        public void Unexecute()
        {
            panel.Data = (byte[])oldData.Clone();

            // 元の挿入位置へ戻す
            cursor.Index = insertIndex;

            Debug.WriteLine($"Insert Unexecute {cursor.Index}");
        }

        public string GetDebugInfo()
        {
            return $"Insert Index={insertIndex}";
        }
    }
}