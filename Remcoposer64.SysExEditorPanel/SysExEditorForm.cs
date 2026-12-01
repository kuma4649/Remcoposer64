using Remcoposer64.Common;
using Remcoposer64.SysExEditorPanel.Command;
using Remcoposer64.UndoRedoManager;
using System.ComponentModel;
using System.Diagnostics;

namespace Remcoposer64.SysExEditorPanel
{
    public partial class SysExEditorForm : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Setting Setting { get; set; } = null;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UndoRedoManager.UndoRedoManager UndoRedoManager { get; private set; }

        public byte[] EditedData { get; private set; } = Array.Empty<byte>();
        public string EditedName { get; private set; } = "";

        public CursorInfo cursor = new CursorInfo();

        const byte WaitCHCS = 0x0C;

        public SysExEditorForm()
        {
            InitializeComponent();
        }

        public virtual void SetContext(Setting setting, UndoRedoManager.UndoRedoManager undoRedoManager)
        {
            Setting = setting;
            UndoRedoManager = undoRedoManager;

            pnlData1.SetContext(Setting, cursor);
        }

        public void SetData(string name, byte[] data)
        {
            tbSysExName.Text = name;
            pnlData1.Data = (byte[])data.Clone();
            //Debug.WriteLine("TabStop:"+pnlData1.TabStop);
            //Debug.WriteLine("CanSelect:" + pnlData1.CanSelect);

            //pnlData1.Focus();

            //Debug.WriteLine("Focused:" + pnlData1.Focused);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            treeView1.SelectedNode = e.Node;
        }

        private void OnAddSysEx(object sender, EventArgs e)
        {
            var parent = treeView1.SelectedNode;
            if (parent == null) return;

            var newNode = parent.Nodes.Add("New SysEx");
            newNode.Tag = new SysExItem(); // 空の SysEx データ
            treeView1.SelectedNode = newNode;
            newNode.BeginEdit(); // 名前編集開始
        }

        private void OnDeleteSysEx(object sender, EventArgs e)
        {
            var node = treeView1.SelectedNode;
            if (node == null) return;

            // プリセットは削除不可にするならここで判定
            node.Remove();
        }

        private void OnSetEvent(object sender, EventArgs e)
        {
            {
                var node = treeView1.SelectedNode;
                if (node == null || node.Tag == null) return;

                var item = (SysExItem)node.Tag;

                // ここで SysExEditResult を返す
                this.EditedName = item.Name;
                this.EditedData = ToBytes(item.HexString);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void treeView1_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if (e.Label == null) return; // キャンセル

            if (e.Node == null) return;
            if (e.Node.Tag == null) return;
            var item = (SysExItem)e.Node.Tag;
            item.Name = e.Label;
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node == null) return;
            if (e.Node.Tag == null) return;
            var item = (SysExItem)e.Node.Tag;
            tbSysExName.Text = item.Name;
            pnlData1.Data = item.Data;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var node = treeView1.SelectedNode;
            if (node == null) return;
            if (node.Tag == null) return;
            var item = (SysExItem)node.Tag;

            tbSysExName.Text = item.Name;
            pnlData1.Data = item.Data;
        }

        public byte[] ToBytes(string HexString)
        {
            var parts = HexString.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var bytes = new List<byte>();
            foreach (var p in parts)
                bytes.Add(Convert.ToByte(p, 16));
            return bytes.ToArray();
        }

        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, System.Windows.Forms.Keys keyData)
        {
            if (!pnlData1.Focused)
            {
                return base.ProcessCmdKey(
                    ref msg,
                    keyData);
            }

            var info = Setting.shortcut.ProcessKey(ShortCutKey.enmCategory.SysExEditor, keyData);
            if (info != null)
            {
                ExecuteShortcut(info);
                return true;
            }

            info = Setting.shortcut.ProcessKey(ShortCutKey.enmCategory.Common, keyData);
            if (info != null)
            {
                ExecuteCommonShortcut(info);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        public void ExecuteCommonShortcut(ShortCutKeyInfo info)
        {
        }

        public void ExecuteShortcut(ShortCutKeyInfo info)
        {
            if (info == null) return;

            DispStatus($"{info}:{info.displayName}");


            if (info.func == ShortCutKey.enmContent.Undo
                && cursor.Editting)
            {
                if (cursor.isInsMode)
                {
                    if (cursor.InsertOldData != null)
                    {
                        pnlData1.Data =
                            (byte[])cursor.InsertOldData.Clone();
                    }

                    cursor.Index =
                        cursor.InsertStartIndex;
                }
                else
                {
                    pnlData1.Data[cursor.Index]
                        = cursor.OldValue;
                }

                cursor.Editting = false;

                pnlData1.Invalidate();
                return;
            }

            if (!cursor.Editting)
            {
                ExecuteShortcutNonEditting(info);
            }
            else
            {
                ExecuteShortcutEditting(info);
            }
        }

        private void ExecuteShortcutNonEditting(ShortCutKeyInfo info)
        {
            switch (info.func)
            {
                case ShortCutKey.enmContent.Cut:
                    if (!DoCopy()) break;
                    ExecuteShortcutNonEditting(new ShortCutKeyInfo { func = ShortCutKey.enmContent.DeleteEvent });
                    break;
                case ShortCutKey.enmContent.Copy:
                    DoCopy();
                    break;
                case ShortCutKey.enmContent.Paste:

                    string text =
                        Clipboard.GetText();

                    if (string.IsNullOrWhiteSpace(text))
                        break;

                    byte[] pdata;

                    try
                    {
                        pdata =
                            ParseClipboardText(text);
                    }
                    catch
                    {
                        WinApi.Beep();
                        break;
                    }

                    UndoRedoManager.Execute(
                        new SysExPasteCommand(
                            pnlData1,
                            cursor,
                            pdata));

                    pnlData1.Invalidate();

                    break;

                case ShortCutKey.enmContent.Undo:
                    UndoRedoManager.Undo();
                    cursor.Editting = false;
                    Debug.WriteLine(UndoRedoManager.GetDebugInfo());
                    pnlData1.Invalidate();
                    break;
                case ShortCutKey.enmContent.Redo:
                    UndoRedoManager.Redo();
                    cursor.Editting = false;
                    Debug.WriteLine(UndoRedoManager.GetDebugInfo());
                    pnlData1.Invalidate();
                    break;

                case ShortCutKey.enmContent.DeleteEvent:

                    if (cursor.HasSelection)
                    {
                        UndoRedoManager.Execute(
                            new SysExDeleteRangeCommand(
                                pnlData1,
                                cursor,
                                cursor.SelectionMin,
                                cursor.SelectionMax));

                        pnlData1.Invalidate();
                        break;
                    }

                    if (cursor.Index >= pnlData1.Data.Length)
                        break;

                    UndoRedoManager.Execute(
                        new SysExDeleteCommand(
                            pnlData1,
                            cursor.Index));

                    pnlData1.Invalidate();
                    break;
                case ShortCutKey.enmContent.BackSpace:
                    if (cursor.Index <= 0)
                        break;

                    UndoRedoManager.Execute(
                        new SysExBackSpaceCommand(
                            pnlData1,
                            cursor,
                            cursor.Index));

                    pnlData1.Invalidate();
                    break;

                case ShortCutKey.enmContent.Right:
                    cursor.Index++;
                    cursor.ClearSelection();
                    if (cursor.Index > pnlData1.Data.Length) cursor.Index = pnlData1.Data.Length;
                    pnlData1.Invalidate();
                    break;
                case ShortCutKey.enmContent.Left:
                    cursor.Index--;
                    cursor.ClearSelection();
                    if (cursor.Index < 0) cursor.Index = 0;
                    pnlData1.Invalidate();
                    break;
                case ShortCutKey.enmContent.Down:
                    cursor.Index += pnlData1.rowDataCount;
                    cursor.ClearSelection();
                    if (cursor.Index > pnlData1.Data.Length) cursor.Index = pnlData1.Data.Length;
                    pnlData1.Invalidate();
                    break;
                case ShortCutKey.enmContent.Up:
                    cursor.Index -= pnlData1.rowDataCount;
                    cursor.ClearSelection();
                    if (cursor.Index < 0) cursor.Index = 0;
                    pnlData1.Invalidate();
                    break;

                case ShortCutKey.enmContent.SelectRight:
                    if (cursor.SelectStart < 0) cursor.SelectStart = cursor.Index;
                    cursor.Index++;
                    if (cursor.Index > pnlData1.Data.Length) cursor.Index = pnlData1.Data.Length;
                    cursor.SelectEnd = Math.Min(cursor.Index, pnlData1.Data.Length - 1);
                    pnlData1.Invalidate();
                    break;
                case ShortCutKey.enmContent.SelectLeft:
                    if (cursor.SelectStart < 0) cursor.SelectStart = cursor.Index;
                    cursor.Index--;
                    if (cursor.Index < 0) cursor.Index = 0;
                    cursor.SelectEnd = cursor.Index;
                    pnlData1.Invalidate();
                    break;
                case ShortCutKey.enmContent.SelectDown:
                    if (cursor.SelectStart < 0) cursor.SelectStart = cursor.Index;
                    cursor.Index += pnlData1.rowDataCount;
                    if (cursor.Index > pnlData1.Data.Length) cursor.Index = pnlData1.Data.Length;
                    cursor.SelectEnd = Math.Min(cursor.Index, pnlData1.Data.Length - 1);
                    pnlData1.Invalidate();
                    break;
                case ShortCutKey.enmContent.SelectUp:
                    if (cursor.SelectStart < 0) cursor.SelectStart = cursor.Index;
                    cursor.Index -= pnlData1.rowDataCount;
                    if (cursor.Index < 0) cursor.Index = 0;
                    cursor.SelectEnd = cursor.Index;
                    pnlData1.Invalidate();
                    break;

                case ShortCutKey.enmContent.ModeChange:
                    cursor.isInsMode = !cursor.isInsMode;
                    pnlData1.Invalidate();
                    break;

                case ShortCutKey.enmContent.Num0:
                case ShortCutKey.enmContent.Num1:
                case ShortCutKey.enmContent.Num2:
                case ShortCutKey.enmContent.Num3:
                case ShortCutKey.enmContent.Num4:
                case ShortCutKey.enmContent.Num5:
                case ShortCutKey.enmContent.Num6:
                case ShortCutKey.enmContent.Num7:
                case ShortCutKey.enmContent.Num8:
                case ShortCutKey.enmContent.Num9:
                case ShortCutKey.enmContent.NumA:
                case ShortCutKey.enmContent.NumB:
                case ShortCutKey.enmContent.NumC:
                case ShortCutKey.enmContent.NumD:
                case ShortCutKey.enmContent.NumE:
                case ShortCutKey.enmContent.NumF:
                    cursor.ClearSelection();
                    int n = (int)info.func - (int)ShortCutKey.enmContent.Num0;

                    // EOFチェック
                    if (cursor.Index >= pnlData1.Data.Length
                        && !cursor.isInsMode)
                    {
                        break;
                    }

                    if (cursor.isInsMode)
                    {
                        cursor.InsertStartIndex =
                            cursor.Index;

                        cursor.InsertOldData =
                            (byte[])pnlData1.Data.Clone();

                        var lst =
                            pnlData1.Data.ToList();

                        lst.Insert(
                            cursor.Index,
                            (byte)n);

                        pnlData1.Data =
                            lst.ToArray();

                        cursor.Editting = true;

                        pnlData1.Invalidate();

                        break;
                    }

                    cursor.Editting = true;
                    if (pnlData1.Data.Length <= cursor.Index)
                        cursor.OldValue = 0;
                    else
                        cursor.OldValue = pnlData1.Data[cursor.Index];
                    pnlData1.Data[cursor.Index] = (byte)n;
                    pnlData1.Invalidate();
                    break;
                case ShortCutKey.enmContent.GT:
                    InsertOrReplaceSpecialCode(0x80);
                    break;
                case ShortCutKey.enmContent.Vl:
                    InsertOrReplaceSpecialCode(0x81);
                    break;
                case ShortCutKey.enmContent.SS:
                    InsertOrReplaceSpecialCode(0x84);
                    break;

            }
        }

        private void ExecuteShortcutEditting(ShortCutKeyInfo info)
        {
            switch (info.func)
            {
                case ShortCutKey.enmContent.H:
                    if (pnlData1.Data[cursor.Index] == WaitCHCS)
                    {
                        cursor.Editting = false;
                        if (cursor.isInsMode)
                        {
                            pnlData1.Data[cursor.Index] = 0x82;

                            UndoRedoManager.Execute(
                                new SysExInsertCommand(
                                    pnlData1,
                                    cursor,
                                    cursor.InsertStartIndex,
                                    cursor.InsertOldData!,
                                    (byte[])pnlData1.Data.Clone()));

                            pnlData1.Invalidate();
                            break;
                        }

                        SetSpecialCode(0x82, cursor.OldValue);
                    }
                    else
                    {
                        if (cursor.isInsMode)
                        {
                            pnlData1.Data =
                                (byte[])cursor.InsertOldData!.Clone();

                            cursor.Index =
                                cursor.InsertStartIndex;
                        }
                        else
                        {
                            pnlData1.Data[cursor.Index]
                                = cursor.OldValue;
                        }

                        cursor.Editting = false;

                        WinApi.Beep();
                        pnlData1.Invalidate();

                        return;
                    }
                    break;
                case ShortCutKey.enmContent.SS:
                    if (pnlData1.Data[cursor.Index] == WaitCHCS)
                    {
                        cursor.Editting = false;
                        if (cursor.isInsMode)
                        {
                            pnlData1.Data[cursor.Index] = 0x83;

                            UndoRedoManager.Execute(
                                new SysExInsertCommand(
                                    pnlData1,
                                    cursor,
                                    cursor.InsertStartIndex,
                                    cursor.InsertOldData!,
                                    (byte[])pnlData1.Data.Clone()));

                            pnlData1.Invalidate();
                            break;
                        }

                        SetSpecialCode(0x83, cursor.OldValue);
                    }
                    else
                    {
                        if (cursor.isInsMode)
                        {
                            pnlData1.Data =
                                (byte[])cursor.InsertOldData!.Clone();

                            cursor.Index =
                                cursor.InsertStartIndex;
                        }
                        else
                        {
                            pnlData1.Data[cursor.Index]
                                = cursor.OldValue;
                        }

                        cursor.Editting = false;

                        WinApi.Beep();
                        pnlData1.Invalidate();

                        return;
                    }
                    break;
                case ShortCutKey.enmContent.Num0:
                case ShortCutKey.enmContent.Num1:
                case ShortCutKey.enmContent.Num2:
                case ShortCutKey.enmContent.Num3:
                case ShortCutKey.enmContent.Num4:
                case ShortCutKey.enmContent.Num5:
                case ShortCutKey.enmContent.Num6:
                case ShortCutKey.enmContent.Num7:
                case ShortCutKey.enmContent.Num8:
                case ShortCutKey.enmContent.Num9:
                case ShortCutKey.enmContent.NumA:
                case ShortCutKey.enmContent.NumB:
                case ShortCutKey.enmContent.NumC:
                case ShortCutKey.enmContent.NumD:
                case ShortCutKey.enmContent.NumE:
                case ShortCutKey.enmContent.NumF:
                    int n;
                    byte newValue;
                    if (cursor.isInsMode)
                    {
                        n =
                            (int)info.func
                            - (int)ShortCutKey.enmContent.Num0;

                        newValue =
                            (byte)(
                                (pnlData1.Data[cursor.Index] << 4)
                                + n
                            );

                        if (newValue > 0x84)
                        {
                            pnlData1.Data =
                                (byte[])cursor.InsertOldData!.Clone();

                            cursor.Index =
                                cursor.InsertStartIndex;

                            cursor.Editting = false;

                            WinApi.Beep();

                            pnlData1.Invalidate();
                            return;
                        }

                        pnlData1.Data[cursor.Index]
                            = newValue;

                        UndoRedoManager.Execute(
                            new SysExInsertCommand(
                                pnlData1,
                                cursor,
                                cursor.InsertStartIndex,
                                cursor.InsertOldData!,
                                (byte[])pnlData1.Data.Clone()));
                        Debug.WriteLine(UndoRedoManager.GetDebugInfo());

                        cursor.Editting = false;

                        pnlData1.Invalidate();
                        break;
                    }

                    cursor.Editting = false;
                    n = (int)info.func - (int)ShortCutKey.enmContent.Num0;
                    newValue = (byte)
                    (
                        (pnlData1.Data[cursor.Index] << 4)
                        + n
                    );

                    if (newValue > 0x84)
                    {
                        pnlData1.Data[cursor.Index] = cursor.OldValue;

                        WinApi.Beep();
                        pnlData1.Invalidate();

                        return;
                    }

                    UndoRedoManager.Execute(
                        new SysExByteChangeCommand(
                            pnlData1,
                            cursor,
                            cursor.Index,
                            cursor.OldValue,
                            newValue,
                            cursor.Index,
                            cursor.Index + 1));
                    Debug.WriteLine(UndoRedoManager.GetDebugInfo());
                    pnlData1.Invalidate();
                    break;
                default:
                    if (cursor.isInsMode)
                    {
                        pnlData1.Data =
                            (byte[])cursor.InsertOldData!.Clone();

                        cursor.Index =
                            cursor.InsertStartIndex;
                    }
                    else
                    {
                        pnlData1.Data[cursor.Index]
                            = cursor.OldValue;
                    }

                    cursor.Editting = false;

                    WinApi.Beep();

                    pnlData1.Invalidate();
                    break;

            }
        }

        private void InsertOrReplaceSpecialCode(byte code)
        {
            cursor.ClearSelection();
            if (cursor.isInsMode)
            {
                cursor.InsertStartIndex =
                    cursor.Index;

                cursor.InsertOldData =
                    (byte[])pnlData1.Data.Clone();

                var lst =
                    pnlData1.Data.ToList();

                lst.Insert(
                    cursor.Index,
                    code);

                pnlData1.Data =
                    lst.ToArray();

                UndoRedoManager.Execute(
                    new SysExInsertCommand(
                        pnlData1,
                        cursor,
                        cursor.InsertStartIndex,
                        cursor.InsertOldData,
                        (byte[])pnlData1.Data.Clone()));

                pnlData1.Invalidate();

                return;
            }

            SetSpecialCode(
                code,
                pnlData1.Data[cursor.Index]);
        }

        private void SetSpecialCode(byte code, byte oldValue)
        {
            if (cursor.Index >= pnlData1.Data.Length)
                return;

            UndoRedoManager.Execute(
                new SysExByteChangeCommand(
                    pnlData1,
                    cursor,
                    cursor.Index,
                    oldValue,
                    code,
                    cursor.Index,
                    cursor.Index + 1));

            pnlData1.Invalidate();
        }

        private byte[] ParseClipboardText(string text)
        {
            List<byte> result = [];

            foreach (string token in
                text.Split(
                    [' ', '\t', '\r', '\n'],
                    StringSplitOptions.RemoveEmptyEntries))
            {
                switch (token.ToUpper())
                {
                    case "GT":
                        result.Add(0x80);
                        break;
                    case "VL":
                        result.Add(0x81);
                        break;
                    case "CH":
                        result.Add(0x82);
                        break;
                    case "CS":
                        result.Add(0x83);
                        break;
                    case "SS":
                        result.Add(0x84);
                        break;
                    default:
                        result.Add(
                            Convert.ToByte(token, 16));
                        break;
                }
            }

            return result.ToArray();
        }

        private string ToClipboardToken(byte value)
        {
            return value switch
            {
                0x80 => "GT",
                0x81 => "VL",
                0x82 => "CH",
                0x83 => "CS",
                0x84 => "SS",
                _ => $"{value:X2}"
            };
        }

        private bool DoCopy()
        {
            if (!cursor.HasSelection)
            {
                if (cursor.Index >= pnlData1.Data.Length)
                    return false;

                Clipboard.SetText(
                    ToClipboardToken(
                        pnlData1.Data[cursor.Index]));

                return true;
            }

            var data =
                pnlData1.Data
                    .Skip(cursor.SelectionMin)
                    .Take(
                        cursor.SelectionMax
                        - cursor.SelectionMin
                        + 1);

            Clipboard.SetText(
                string.Join(
                    " ",
                    data.Select(
                        a => ToClipboardToken(a))));

            return true;
        }

        private void DispStatus(string v)
        {
        }
    }
}