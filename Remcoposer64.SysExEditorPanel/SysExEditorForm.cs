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

            if (setting.SysEx == null||string.IsNullOrEmpty( setting.SysEx.Name))
            {
                setting.SysEx = makeDefaultTree();
            }
            treeView1.Nodes.Clear();
            BuildTree(treeView1.Nodes, setting.SysEx);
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
            var (folderNode, folder) = GetCurrentFolder();

            if (folderNode == null
                || folder == null)
            {
                return;
            }

            var item = new SysExItem()
            {
                Name = "New SysEx",
                Data = []
            };

            folder.Items.Add(item);

            var node = folderNode.Nodes.Add(item.Name);

            node.Tag = item;

            treeView1.SelectedNode = node;
            node.BeginEdit();
        }

        private (TreeNode Node, SysExFolder Folder) GetCurrentFolder()
        {
            var node = treeView1.SelectedNode;

            if (node == null)
                return (null, null);

            if (node.Tag is SysExFolder folder)
                return (node, folder);

            if (node.Parent?.Tag is SysExFolder parentFolder)
                return (node.Parent, parentFolder);

            return (null, null);
        }

        private void OnDeleteSysEx(object sender, EventArgs e)
        {
            var node = treeView1.SelectedNode;
            if (node == null)
                return;
            
            if (node.Parent == null)
                return;

            if (node.Tag is SysExItem item)
            {
                if (node.Parent?.Tag is SysExFolder folder)
                {
                    folder.Items.Remove(item);
                }
            }
            else if (node.Tag is SysExFolder folder)
            {
                if (node.Parent?.Tag is SysExFolder parentFolder)
                {
                    parentFolder.Folders.Remove(folder);
                }
            }

            node.Remove();
        }

        private void OnSetEvent(
            object sender,
            EventArgs e)
        {
            var node = treeView1.SelectedNode;

            if (node?.Tag is not SysExItem item)
                return;

            EditedName = item.Name;
            EditedData = (byte[])item.Data.Clone();

            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosing(
            FormClosingEventArgs e)
        {
            if (ConfirmSaveCurrentItem()
                == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            base.OnFormClosing(e);
        }

        private void treeView1_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if (e.Label == null) return; // キャンセル

            if (e.Node == null) return;
            if (e.Node.Tag == null) return;
            if (e.Node.Tag is SysExItem item)
            {
                item.Name = e.Label;
            }
            else if (e.Node.Tag is SysExFolder folder)
            {
                folder.Name = e.Label;
            }
        }

        private void treeView1_BeforeSelect(
            object sender,
            TreeViewCancelEventArgs e)
        {
            if (ConfirmSaveCurrentItem()
                == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node == null) return;
            if (e.Node.Tag == null) return;

            if (e.Node.Tag is SysExItem item)
            {
                tbSysExName.Text = item.Name;
                pnlData1.Data = (byte[])item.Data.Clone();
            }
            else
            {
                tbSysExName.Text = "";
                pnlData1.Data = [];
            }
        }

        private void btnUpdate_Click(
            object sender,
            EventArgs e)
        {
            SaveCurrentItem();
        }

        //public byte[] ToBytes(string HexString)
        //{
        //    var parts = HexString.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        //    var bytes = new List<byte>();
        //    foreach (var p in parts)
        //        bytes.Add(Convert.ToByte(p, 16));
        //    return bytes.ToArray();
        //}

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
                int v;
                v = cursor.Index < pnlData1.Data.Length ? pnlData1.Data[cursor.Index] : -1;
                if(v!=-1)
                {
                    tsslStatus.Text = $"Value: ${v:X2}({v})";
                }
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
                case ShortCutKey.enmContent.Enter:
                case ShortCutKey.enmContent.Space:
                case ShortCutKey.enmContent.Tab:
                case ShortCutKey.enmContent.Right:
                    byte newValue1;
                    if (cursor.isInsMode)
                    {
                        newValue1 = (byte)(pnlData1.Data[cursor.Index]);
                        pnlData1.Data[cursor.Index] = newValue1;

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
                    newValue1 = (byte)(pnlData1.Data[cursor.Index]);

                    UndoRedoManager.Execute(
                        new SysExByteChangeCommand(
                            pnlData1,
                            cursor,
                            cursor.Index,
                            cursor.OldValue,
                            newValue1,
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

                    if(info.func != ShortCutKey.enmContent.DeleteEvent
                        && info.func != ShortCutKey.enmContent.BackSpace
                        && info.func != ShortCutKey.enmContent.Escape
                        && info.func != ShortCutKey.enmContent.Left
                        )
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

                int pos =
                    Math.Min(
                        cursor.Index,
                        pnlData1.Data.Length);

                lst.Insert(
                    pos,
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

            SetSpecialCode(code);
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

        private void SetSpecialCode(byte code)
        {
            if (cursor.Index >= pnlData1.Data.Length)
            {
                cursor.InsertStartIndex =
                    cursor.Index;

                cursor.InsertOldData =
                    (byte[])pnlData1.Data.Clone();

                var lst = pnlData1.Data.ToList();
                lst.Add(code);

                pnlData1.Data = lst.ToArray();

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

            var oldValue =
                pnlData1.Data[cursor.Index];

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

        private void btnSetEvent_Click(object sender, EventArgs e)
        {

        }

        private void btnCS_Click(object sender, EventArgs e)
            => InsertOrReplaceSpecialCode(0x83);

        private void btnSS_Click(object sender, EventArgs e)
            => InsertOrReplaceSpecialCode(0x84);

        private void btnGT_Click(object sender, EventArgs e)
            => InsertOrReplaceSpecialCode(0x80);

        private void btnVL_Click(object sender, EventArgs e)
            => InsertOrReplaceSpecialCode(0x81);

        private void btnCH_Click(object sender, EventArgs e)
            => InsertOrReplaceSpecialCode(0x82);

        private SysExFolder makeDefaultTree()
        {
            var root = new SysExFolder()
            {
                Name = "SysEx"
            };

            var reset = new SysExFolder()
            {
                Name = "Reset"
            };

            var gsReset = new SysExItem()
            {
                Name = "GS Reset",
                Data = new byte[] { 0xF0, 0x41, 0x10, 0x42, 0x12, 0x40, 0x00, 0x7F, 0x00, 0x41, 0xF7 },
                HexString = "F0 41 10 42 12 40 00 7F 00 41 F7"
            };

            var gmReset = new SysExItem()
            {
                Name = "GM Reset",
                Data = new byte[] { 0xF0, 0x7E, 0x7F, 0x09, 0x01, 0xF7 },
                HexString = "F0 7E 7F 09 01 F7"
            };

            var xgReset = new SysExItem()
            {
                Name = "XG Reset",
                Data = new byte[] { 0xF0, 0x43, 0x10, 0x4C, 0x00, 0x00, 0x7E, 0x00, 0xF7 },
                HexString = "F0 43 10 4C 00 00 7E 00 F7"
            };

            reset.Items.Add(gsReset);
            reset.Items.Add(gmReset);
            reset.Items.Add(xgReset);

            root.Folders.Add(reset);

            return root;
        }

        private void BuildTree(TreeNodeCollection nodes, SysExFolder folder)
        {
            var node = nodes.Add(folder.Name);

            node.Tag = folder;

            foreach (var f in folder.Folders)
            {
                BuildTree(node.Nodes, f);
            }

            foreach (var item in folder.Items)
            {
                var itemNode = node.Nodes.Add(item.Name);
                itemNode.Tag = item;
            }
        }

        private bool IsModified()
        {
            var node = treeView1.SelectedNode;

            if (node?.Tag is not SysExItem item)
                return false;

            return
                tbSysExName.Text != item.Name
                || !(item.Data ?? [])
                        .SequenceEqual(
                            pnlData1.Data ?? []);
        }

        private void SaveCurrentItem()
        {
            var node = treeView1.SelectedNode;

            if (node?.Tag is not SysExItem item)
                return;

            item.Name = tbSysExName.Text;
            item.Data = (byte[])pnlData1.Data.Clone();

            node.Text = item.Name;
        }

        private DialogResult ConfirmSaveCurrentItem()
        {
            if (!IsModified())
                return DialogResult.No;

            var r =
                MessageBox.Show(
                    "Would you like to save your current edits?",
                    "SysEx Editor",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                SaveCurrentItem();
            }

            return r;
        }

    }
}