using Remcoposer64.Common;
using Remcoposer64.SysExEditorPanel.Command;
using Remcoposer64.UndoRedoManager;
using System.ComponentModel;
using System.Diagnostics;
using System.IO.Packaging;
using System.Reflection.Metadata;
using System.Text;

namespace Remcoposer64.SysExEditorPanel
{
    public partial class frmSysExEditor : Form
    {
        private const byte WaitCHCS = 0x0C;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Setting Setting { get; set; } = null;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public UndoRedoManager.UndoRedoManager UndoRedoManager { get; private set; }

        public byte[] EditedData { get; private set; } = Array.Empty<byte>();
        public string EditedName { get; private set; } = "";

        public CursorInfo cursor = new CursorInfo();

        private SysExFolder workSysEx;

        private bool treeModified;
        private SysExItem? currentItem;
        private TreeNode? currentNode;
        private SysExItem? srcItem;
        private TreeNode? srcNode;
        private object? clipboardNodeData;
        private bool clipboardCutMode;
        private TreeNode? clipboardNode;
        private int activePanel = 0;

        public frmSysExEditor()
        {
            InitializeComponent();
            Icon = Remcoposer64.Common.Common.AppIcon;

        }

        public virtual void SetContext(Setting setting, UndoRedoManager.UndoRedoManager undoRedoManager)
        {
            Setting = setting;
            UndoRedoManager = undoRedoManager;

            pnlDataEditor.SetContext(Setting, cursor);
            pnlpGSLCD.SetContext(Setting, cursor);
            pnlp8850LCD.SetContext(Setting, cursor);
            pnlpXGLCD.SetContext(Setting, cursor);

            if (setting.SysEx == null || string.IsNullOrEmpty(setting.SysEx.Name))
            {
                setting.SysEx = makeDefaultTree();
            }
            workSysEx = setting.SysEx.DeepClone();
            treeModified = false;

            treeView1.Nodes.Clear();
            BuildTree(treeView1.Nodes, workSysEx);
            if (treeView1.Nodes.Count > 0)
            {
                treeView1.Nodes[0].Expand();
            }
            ChangeActivePanel(activePanel);
        }

        public void SetData(string name, byte[] data)
        {
            tbSysExName.Text = name;
            pnlDataEditor.Data = (byte[])data.Clone();
            tbPage.Text = GetPageNo(data).ToString();

            currentItem = new()
            {
                Name = name,
                Data = (byte[])data.Clone()
            };

            srcItem = new()
            {
                Name = name,
                Data = (byte[])data.Clone()
            };
        }

        private static int GetPageNo(byte[] dat)
        {
            if (dat == null || dat.Length < 9)
                return 1;

            // GS Display SysEx判定
            if (dat[0] != 0xF0 ||
                dat[1] != 0x41 ||
                dat[2] != 0x10 ||
                dat[3] != 0x45 ||
                dat[4] != 0x12)
                return 1;

            int ptr = 5;

            // CSをスキップ
            if (dat[ptr] == 0x83)
                ptr++;

            if (dat.Length < ptr + 3)
                return 1;

            // アドレス取得
            int adr = (dat[ptr] << 16)
                    | (dat[ptr + 1] << 8)
                    | dat[ptr + 2];

            // 10ページ分を調査
            for (int i = 0; i < 10; i++)
            {
                int start = 0x10_00_00
                          + (i / 2 + 1) * 0x100
                          + (i % 2) * 0x40;

                if (adr >= start && adr <= start + 0x3F)
                {
                    return (i + 1);
                }
            }

            return 1;
        }

        private void SysExEditorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = false;
            DialogResult res = ConfirmSaveCurrentItem();

            if (res == DialogResult.Cancel)
            {
                e.Cancel = true;
                return;
            }

            // 終了時は必ずツリーの内容をSetting.SysExにセットする
            Setting.SysEx = workSysEx;

            // 返却用のデータをセットしウィンドウを閉じる
            // ・編集を行い、アイテムの更新も必要だった
            if (res == DialogResult.Yes)
            {
                EditedName = tbSysExName.Text;
                EditedData = (byte[])pnlDataEditor.Data.Clone();
                this.DialogResult = DialogResult.OK;
                return;
            }

            // 返却用のデータをクリアしウィンドウを閉じる
            // ・編集は行ったが、結局不要だったため閉じた
            // ・アイテムを選んでしまったがその後、結局不要だった事に気付き閉じた
            // などなど
            if (res == DialogResult.No)
            {
                EditedName = "";
                EditedData = [];
                //Setting.SysEx = workSysEx;
                this.DialogResult = DialogResult.No;
                return;
            }

            //// キャンセルの場合は、編集に戻る
            //// ・まだ編集を行いたい
            //e.Cancel = true;
            //return;
        }

        private void SysExEditorForm_Shown(object sender, EventArgs e)
        {
            pnlDataEditor.Focus();
        }

        private void tsbDisplayLetter_Click(object sender, EventArgs e)
        {
            ChangeActivePanel(0);
            string msg;
            bool isGS;

            (msg, isGS) = DisplayLetterGenerator.Make(pnlDataEditor.Data);

            frmDisplayLetter frm = new frmDisplayLetter();
            frm.IsGS = isGS;
            frm.Message = msg;
            DialogResult res = frm.ShowDialog();

            if (res != DialogResult.OK)
                return;

            msg = frm.DisplayText;

            isGS = frm.IsGS;

            byte[] data =
                DisplayLetterGenerator.Make(
                    msg,
                    isGS);

            UndoRedoManager.Execute(new SysExLoadCommand(
             tbSysExName,
             pnlDataEditor,
             tbSysExName.Text,
             pnlDataEditor.Data,
             $"LCD:{msg}",
             data));

            pnlDataEditor.Focus();

        }

        private void tsbGSLCDPatternEditor_Click(object sender, EventArgs e)
        {
            ChangeActivePanel(1);
            if (tsbGSLCDPatternEditor.Checked)
            {
                pnlpGSLCD.Load(pnlDataEditor.Data);
                tbPage.Text = GetPageNo(pnlDataEditor.Data).ToString();
            }
            else
            {
                // 
                if (pnlpGSLCD.Edit)
                {
                    DialogResult result = CenteredMessageBox.Show(
                        "Do you want to apply the LCD editing results to the edit data ?",
                        "LCD",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (result == DialogResult.OK)
                    {
                        // pnlDataEditor.Dataの更新
                        byte[] data = pnlpGSLCD.SaveGS();

                        if (!int.TryParse(tbPage.Text, out int page)
                            || page < 1 || page > 10)
                            page = 1;

                        data = Make(data, page);

                        UndoRedoManager.Execute(new SysExLoadCommand(
                            tbSysExName,
                            pnlDataEditor,
                            tbSysExName.Text,
                            pnlDataEditor.Data,
                            tbSysExName.Text,
                            data));
                    }
                }
            }
        }

        public static byte[] Make(byte[] pattern, int page)
        {
            if (pattern == null || pattern.Length != 64)
                throw new ArgumentException("Pattern must be 64 bytes.");

            if (page < 1 || page > 10)
                throw new ArgumentOutOfRangeException(nameof(page));

            byte[] result = new byte[75];

            // ページ番号からアドレスを計算
            int p = page - 1;
            byte adrMid = (byte)(p / 2 + 1);
            byte adrLow = (byte)((p % 2) * 0x40);

            // Header
            byte[] header =
            {
                0xF0, 0x41, 0x10, 0x45, 0x12,
                0x83,                   // CS
                0x10, adrMid,  adrLow // Address
            };

            Array.Copy(header, result, header.Length);

            // LCD Pattern
            Array.Copy(pattern, 0, result, 9, 64);

            // SS + EOX
            result[73] = 0x84;
            result[74] = 0xF7;

            return result;
        }

        private void tsb8850LCDPatternEditor_Click(object sender, EventArgs e)
        {
            ChangeActivePanel(2);
        }

        private void tsbXGLCDPatternEditor_Click(object sender, EventArgs e)
        {
            ChangeActivePanel(3);
            if (tsbXGLCDPatternEditor.Checked)
            {
                pnlpXGLCD.Load(pnlDataEditor.Data);
            }
            else
            {
                // 
                if (pnlpXGLCD.Edit)
                {
                    DialogResult result = CenteredMessageBox.Show(this,
                        "Do you want to apply the LCD editing results to the edit data ?",
                        "LCD",
                        MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                    if (result == DialogResult.OK)
                    {
                        // pnlDataEditor.Dataの更新
                        byte[] data = pnlpXGLCD.SaveXG();
                        data = MakeXG(data);

                        UndoRedoManager.Execute(new SysExLoadCommand(
                            tbSysExName,
                            pnlDataEditor,
                            tbSysExName.Text,
                            pnlDataEditor.Data,
                            tbSysExName.Text,
                            data));
                    }
                }
            }
        }

        public static byte[] MakeXG(byte[] pattern)
        {
            ArgumentNullException.ThrowIfNull(pattern);

            byte[] result = new byte[pattern.Length + 8];

            byte[] header =
            {
                0xF0, 0x43, 0x10, 0x4C,
                0x07, 0x00, 0x00
            };

            Array.Copy(header, result, header.Length);
            Array.Copy(pattern, 0, result, 7, pattern.Length);

            result[result.Length - 1] = 0xF7;

            return result;
        }

        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            treeView1.SelectedNode = e.Node;
        }

        private void treeView1_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            DecideNode(e.Node);
        }

        private void treeView1_AfterLabelEdit(object sender, NodeLabelEditEventArgs e)
        {
            if (e.Label == null) return; // キャンセル

            if (e.Node == null) return;
            if (e.Node.Tag == null) return;


            if (e.Node.Tag is SysExItem item)
            {
                UndoRedoManager.Execute(new TreeRenameSysExCommand(
                    item,
                    e.Node,
                    item.Name,
                    e.Label));
                //moveItem.Name = e.Label;
                treeModified = true;
            }
            else if (e.Node.Tag is SysExFolder folder)
            {
                UndoRedoManager.Execute(new TreeRenameFolderCommand(
                    folder,
                    e.Node,
                    folder.Name,
                    e.Label));
                //folder.Name = e.Label;
                treeModified = true;
            }
        }

        private void treeView1_KeyPress(object sender, KeyPressEventArgs e)
        {
            switch (e.KeyChar)
            {
                case '\r':
                    TreeNode tn = treeView1.SelectedNode;
                    DecideNode(tn);
                    e.Handled = true;
                    break;
            }
        }


        private void contextMenuStrip1_Opening(
            object sender,
            CancelEventArgs e)
        {
            var node = treeView1.SelectedNode;

            bool isFolder =
                node?.Tag is SysExFolder;

            bool isItem =
                node?.Tag is SysExItem;

            tsmiAddFolder.Enabled =
                isFolder;

            tsmiRegistSysEx.Enabled =
                GetCurrentFolder().Folder != null;

            tsmiDeleteFolder.Enabled =
                isFolder
                && node?.Parent != null;

            tsmiDeleteSysEx.Enabled =
                isItem;
        }

        private void tsmiAddFolder_Click(object sender, EventArgs e)
        {
            var (parentNode, parentFolder)
                = GetCurrentFolder();

            if (parentNode == null
                || parentFolder == null)
            {
                return;
            }

            var folder = new SysExFolder()
            {
                Name = "New Folder"
            };

            //var cmd =
            //    new TreeAddFolderCommand(
            //        parentFolder,
            //        parentNode,
            //        folder, 
            //        BuildTree);
            var cmd =
                new TreeAddFolderCommand(
                    parentFolder,
                    parentNode,
                    folder);

            UndoRedoManager.Execute(cmd);

            treeModified = true;

            treeView1.SelectedNode =
                cmd.CreatedNode;

            cmd.CreatedNode.BeginEdit();
        }

        private void tsmiDeleteFolder_Click(object sender, EventArgs e)
        {
            var node =
                treeView1.SelectedNode;

            if (node == null)
                return;

            if (node.Tag is not SysExFolder folder)
                return;

            // Rootフォルダは削除禁止
            if (node.Parent == null)
                return;

            if (node.Parent.Tag is not SysExFolder parentFolder)
                return;

            UndoRedoManager.Execute(
                new TreeDeleteFolderCommand(
                    parentFolder,
                    node.Parent,
                    folder,
                    node));

            treeModified = true;

            if (currentNode == node)
            {
                currentItem = null;
                currentNode = null;

                tbSysExName.Text = "";
                pnlDataEditor.Data = [];
            }
        }

        private void tsmiRegistSysEx_Click(object sender, EventArgs e)
        {
            var (folderNode, folder) = GetCurrentFolder();

            if (folderNode == null
                || folder == null)
            {
                return;
            }

            var item = new SysExItem()
            {
                Name = string.IsNullOrWhiteSpace(tbSysExName.Text)
                    ? "New SysEx"
                    : tbSysExName.Text,

                Data = (byte[])pnlDataEditor.Data.Clone()
            };

            var cmd = new TreeAddSysExCommand(
                folder,
                folderNode,
                item);

            UndoRedoManager.Execute(cmd);

            treeModified = true;

            treeView1.SelectedNode = cmd.CreatedNode;
            LoadItem(item, cmd.CreatedNode);
        }

        private void tsmiDeleteSysEx_Click(object sender, EventArgs e)
        {
            var node = treeView1.SelectedNode;

            if (node == null)
                return;

            if (node.Tag is not SysExItem item)
                return;

            if (node.Parent?.Tag is not SysExFolder folder)
                return;

            UndoRedoManager.Execute(
                new TreeDeleteSysExCommand(
                    folder,
                    (TreeNode)node.Parent,
                    item,
                    node));

            treeModified = true;

            if (ReferenceEquals(item, currentItem))
            {
                currentItem = null;
                currentNode = null;

                tbSysExName.Text = "";
                pnlDataEditor.Data = [];
            }
        }

        private void tsmiSetEvent_Click(object sender, EventArgs e)
        {
            SetEventAndCloseWindow();
        }


        private void btnUpdate_Click(object sender, EventArgs e)
            => SaveCurrentItem();

        private void btnSetEvent_Click(object sender, EventArgs e)
            => SetEventAndCloseWindow();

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





        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            var info = Setting.shortcut.ProcessKey(ShortCutKey.enmCategory.SysExEditor, keyData);

            if (info != null)
            {
                if (info.func == ShortCutKey.enmContent.DeleteTreeNode
                    || info.func == ShortCutKey.enmContent.InsertTreeNode
                    || info.func == ShortCutKey.enmContent.InsertTreeFolder)
                {
                    treeView1.Focus();
                }

                if (treeView1.Focused)
                {
                    bool handled = ExecuteShortcutForTree(info);
                    if (handled) return true;
                    return base.ProcessCmdKey(ref msg, keyData);
                }

                if (pnlDataEditor.Focused)
                {
                    bool handled = ExecuteShortcut(info);
                    int v;
                    v = cursor.Index < pnlDataEditor.Data.Length ? pnlDataEditor.Data[cursor.Index] : -1;
                    if (v != -1)
                    {
                        tsslStatus.Text = $"Value: ${v:X2}({v})";
                    }
                    if (handled) return true;
                    return base.ProcessCmdKey(ref msg, keyData);
                }
            }

            info = Setting.shortcut.ProcessKey(ShortCutKey.enmCategory.Common, keyData);
            if (info != null)
            {
                ExecuteCommonShortcut(info);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private bool ExecuteShortcutForTree(ShortCutKeyInfo info)
        {
            if (info == null) return false;

            DispStatus($"{info}:{info.displayName}");

            bool handled = false;

            switch (info.func)
            {
                case ShortCutKey.enmContent.Cut:
                    handled = true;

                    if (treeView1.SelectedNode?.Tag is SysExItem)
                    {

                        clipboardNode = treeView1.SelectedNode;
                        SysExItem cutItem = (SysExItem)clipboardNode.Tag;
                        clipboardNodeData = cutItem;
                        clipboardCutMode = true;

                        if (clipboardNode.Parent?.Tag is not SysExFolder parentFolder)
                        {
                            WinApi.Beep();
                            break;
                        }

                        UndoRedoManager.Execute(
                            new TreeDeleteSysExCommand(
                                parentFolder,
                                (TreeNode)clipboardNode.Parent,
                                cutItem,
                                clipboardNode));

                        break;
                    }
                    else if (treeView1.SelectedNode?.Tag is SysExFolder cutFolder)
                    {
                        clipboardNode = treeView1.SelectedNode;
                        clipboardNodeData = cutFolder;
                        clipboardCutMode = true;

                        if (clipboardNode.Parent?.Tag is not SysExFolder parentFolder)
                        {
                            WinApi.Beep();
                            break;
                        }

                        UndoRedoManager.Execute(
                            new TreeDeleteFolderCommand(
                                parentFolder,
                                (TreeNode)clipboardNode.Parent,
                                cutFolder,
                                clipboardNode));

                        break;
                    }
                    else
                    {
                        WinApi.Beep();
                        break;
                    }

                case ShortCutKey.enmContent.Copy:
                    handled = true;

                    clipboardNode = null;

                    if (treeView1.SelectedNode?.Tag
                        is SysExItem item)
                    {
                        clipboardNodeData =
                            item.DeepClone();

                        clipboardCutMode = false;
                    }
                    else if (treeView1.SelectedNode?.Tag
                        is SysExFolder folder)
                    {
                        clipboardNodeData =
                            folder.DeepClone();

                        clipboardCutMode = false;
                    }

                    break;

                case ShortCutKey.enmContent.Paste:
                    handled = true;
                    var (targetNode, targetFolder)
                        = GetCurrentFolder();

                    if (targetNode == null
                        || targetFolder == null)
                    {
                        WinApi.Beep();
                        break;
                    }

                    //
                    // Cut → Move
                    //
                    if (clipboardCutMode)
                    {
                        if (clipboardNodeData is SysExItem moveItem)
                        {
                            var cmd =
                                new TreeAddSysExCommand(
                                    targetFolder,
                                    targetNode,
                                    moveItem);

                            UndoRedoManager.Execute(cmd);

                            treeView1.SelectedNode =
                                cmd.CreatedNode;

                            clipboardNode = null;
                            clipboardNodeData = null;
                            clipboardCutMode = false;

                            treeModified = true;
                        }
                        else if (clipboardNodeData is SysExFolder moveFolder)
                        {
                            var cmd =
                                new TreeAddFolderCommand(
                                    targetFolder,
                                    targetNode,
                                    moveFolder);

                            UndoRedoManager.Execute(cmd);

                            treeView1.SelectedNode =
                                cmd.CreatedNode;

                            clipboardNode = null;
                            clipboardNodeData = null;
                            clipboardCutMode = false;

                            treeModified = true;
                        }

                        break;
                    }

                    //
                    // Copy → Add
                    //
                    if (clipboardNodeData is SysExItem srcItem)
                    {
                        var cmd =
                            new TreeAddSysExCommand(
                                targetFolder,
                                targetNode,
                                srcItem.DeepClone());

                        UndoRedoManager.Execute(cmd);

                        treeView1.SelectedNode =
                            cmd.CreatedNode;

                        treeModified = true;
                    }
                    else if (clipboardNodeData is SysExFolder srcFolder)
                    {
                        var cmd =
                            new TreeAddFolderCommand(
                                targetFolder,
                                targetNode,
                                srcFolder.DeepClone());

                        UndoRedoManager.Execute(cmd);

                        treeView1.SelectedNode =
                            cmd.CreatedNode;

                        treeModified = true;
                    }

                    break;

                case ShortCutKey.enmContent.Undo:
                    handled = true;
                    UndoRedoManager.Undo();
                    cursor.Editting = false;
                    Debug.WriteLine(UndoRedoManager.GetDebugInfo());
                    treeView1.Invalidate();
                    break;

                case ShortCutKey.enmContent.Redo:
                    handled = true;
                    UndoRedoManager.Redo();
                    cursor.Editting = false;
                    Debug.WriteLine(UndoRedoManager.GetDebugInfo());
                    treeView1.Invalidate();
                    break;

                case ShortCutKey.enmContent.Escape:
                    handled = true;
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    break;

                case ShortCutKey.enmContent.InsertTreeNode:
                    handled = true;
                    tsmiRegistSysEx_Click(null, null);
                    break;

                case ShortCutKey.enmContent.InsertTreeFolder:
                    handled = true;
                    tsmiAddFolder_Click(null, null);
                    break;

                case ShortCutKey.enmContent.DeleteTreeNode:
                    if (treeView1.SelectedNode == null) break;
                    if (treeView1.SelectedNode.Tag is SysExItem)
                    {
                        tsmiDeleteSysEx_Click(null, null);
                    }
                    else if (treeView1.SelectedNode.Tag is SysExFolder)
                    {
                        tsmiDeleteFolder_Click(null, null);
                    }
                    handled = true;
                    break;
            }

            return handled;
        }

        private void ExecuteCommonShortcut(ShortCutKeyInfo info)
        {
        }

        private bool ExecuteShortcut(ShortCutKeyInfo info)
        {
            if (info == null) return false;

            DispStatus($"{info}:{info.displayName}");


            if (info.func == ShortCutKey.enmContent.Undo
                && cursor.Editting)
            {
                if (cursor.isInsMode)
                {
                    if (cursor.InsertOldData != null)
                    {
                        pnlDataEditor.Data =
                            (byte[])cursor.InsertOldData.Clone();
                    }

                    cursor.Index =
                        cursor.InsertStartIndex;
                }
                else
                {
                    pnlDataEditor.Data[cursor.Index]
                        = cursor.OldValue;
                }

                cursor.Editting = false;

                pnlDataEditor.Invalidate();
                return true;
            }

            if (!cursor.Editting)
            {
                return ExecuteShortcutNonEditting(info);
            }
            else
            {
                return ExecuteShortcutEditting(info);
            }
        }

        private bool ExecuteShortcutNonEditting(ShortCutKeyInfo info)
        {
            switch (info.func)
            {
                case ShortCutKey.enmContent.Escape:
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    return true;

                case ShortCutKey.enmContent.Cut:
                    if (!DoCopy()) break;
                    ExecuteShortcutNonEditting(new ShortCutKeyInfo { func = ShortCutKey.enmContent.DeleteEvent });
                    break;
                case ShortCutKey.enmContent.Copy:
                    DoCopy();
                    return true;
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
                            pnlDataEditor,
                            cursor,
                            pdata));

                    pnlDataEditor.Invalidate();

                    return true;

                case ShortCutKey.enmContent.Undo:
                    UndoRedoManager.Undo();
                    cursor.Editting = false;
                    Debug.WriteLine(UndoRedoManager.GetDebugInfo());
                    pnlDataEditor.Invalidate();
                    return true;
                case ShortCutKey.enmContent.Redo:
                    UndoRedoManager.Redo();
                    cursor.Editting = false;
                    Debug.WriteLine(UndoRedoManager.GetDebugInfo());
                    pnlDataEditor.Invalidate();
                    return true;

                case ShortCutKey.enmContent.DeleteEvent:

                    if (cursor.HasSelection)
                    {
                        UndoRedoManager.Execute(
                            new SysExDeleteRangeCommand(
                                pnlDataEditor,
                                cursor,
                                cursor.SelectionMin,
                                cursor.SelectionMax));

                        pnlDataEditor.Invalidate();
                        return true;
                    }

                    if (cursor.Index >= pnlDataEditor.Data.Length)
                        return false;

                    UndoRedoManager.Execute(
                        new SysExDeleteCommand(
                            pnlDataEditor,
                            cursor.Index));

                    pnlDataEditor.Invalidate();
                    return true;
                case ShortCutKey.enmContent.BackSpace:
                    if (cursor.Index <= 0)
                        return false;

                    UndoRedoManager.Execute(
                        new SysExBackSpaceCommand(
                            pnlDataEditor,
                            cursor,
                            cursor.Index));

                    pnlDataEditor.Invalidate();
                    return true;

                case ShortCutKey.enmContent.Right:
                    cursor.Index++;
                    cursor.ClearSelection();
                    if (cursor.Index > pnlDataEditor.Data.Length) cursor.Index = pnlDataEditor.Data.Length;
                    pnlDataEditor.Invalidate();
                    return true;
                case ShortCutKey.enmContent.Left:
                    cursor.Index--;
                    cursor.ClearSelection();
                    if (cursor.Index < 0) cursor.Index = 0;
                    pnlDataEditor.Invalidate();
                    return true;
                case ShortCutKey.enmContent.Down:
                    cursor.Index += pnlDataEditor.rowDataCount;
                    cursor.ClearSelection();
                    if (cursor.Index > pnlDataEditor.Data.Length) cursor.Index = pnlDataEditor.Data.Length;
                    pnlDataEditor.Invalidate();
                    return true;
                case ShortCutKey.enmContent.Up:
                    cursor.Index -= pnlDataEditor.rowDataCount;
                    cursor.ClearSelection();
                    if (cursor.Index < 0) cursor.Index = 0;
                    pnlDataEditor.Invalidate();
                    return true;

                case ShortCutKey.enmContent.SelectRight:
                    if (cursor.SelectStart < 0) cursor.SelectStart = cursor.Index;
                    cursor.Index++;
                    if (cursor.Index > pnlDataEditor.Data.Length) cursor.Index = pnlDataEditor.Data.Length;
                    cursor.SelectEnd = Math.Min(cursor.Index, pnlDataEditor.Data.Length - 1);
                    pnlDataEditor.Invalidate();
                    return true;
                case ShortCutKey.enmContent.SelectLeft:
                    if (cursor.SelectStart < 0) cursor.SelectStart = cursor.Index;
                    cursor.Index--;
                    if (cursor.Index < 0) cursor.Index = 0;
                    cursor.SelectEnd = cursor.Index;
                    pnlDataEditor.Invalidate();
                    return true;
                case ShortCutKey.enmContent.SelectDown:
                    if (cursor.SelectStart < 0) cursor.SelectStart = cursor.Index;
                    cursor.Index += pnlDataEditor.rowDataCount;
                    if (cursor.Index > pnlDataEditor.Data.Length) cursor.Index = pnlDataEditor.Data.Length;
                    cursor.SelectEnd = Math.Min(cursor.Index, pnlDataEditor.Data.Length - 1);
                    pnlDataEditor.Invalidate();
                    return true;
                case ShortCutKey.enmContent.SelectUp:
                    if (cursor.SelectStart < 0) cursor.SelectStart = cursor.Index;
                    cursor.Index -= pnlDataEditor.rowDataCount;
                    if (cursor.Index < 0) cursor.Index = 0;
                    cursor.SelectEnd = cursor.Index;
                    pnlDataEditor.Invalidate();
                    return true;

                case ShortCutKey.enmContent.ModeChange:
                    cursor.isInsMode = !cursor.isInsMode;
                    pnlDataEditor.Invalidate();
                    return true;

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
                    if (cursor.Index >= pnlDataEditor.Data.Length
                        && !cursor.isInsMode)
                    {
                        return false;
                    }

                    if (cursor.isInsMode)
                    {
                        cursor.InsertStartIndex =
                            cursor.Index;

                        cursor.InsertOldData =
                            (byte[])pnlDataEditor.Data.Clone();

                        var lst =
                            pnlDataEditor.Data.ToList();

                        lst.Insert(
                            cursor.Index,
                            (byte)n);

                        pnlDataEditor.Data =
                            lst.ToArray();

                        cursor.Editting = true;

                        pnlDataEditor.Invalidate();

                        return true;
                    }

                    cursor.Editting = true;
                    if (pnlDataEditor.Data.Length <= cursor.Index)
                        cursor.OldValue = 0;
                    else
                        cursor.OldValue = pnlDataEditor.Data[cursor.Index];
                    pnlDataEditor.Data[cursor.Index] = (byte)n;
                    pnlDataEditor.Invalidate();
                    return true;
                case ShortCutKey.enmContent.GT:
                    InsertOrReplaceSpecialCode(0x80);
                    return true;
                case ShortCutKey.enmContent.Vl:
                    InsertOrReplaceSpecialCode(0x81);
                    return true;
                case ShortCutKey.enmContent.SS:
                    InsertOrReplaceSpecialCode(0x84);
                    return true;

            }

            return false;
        }

        private bool ExecuteShortcutEditting(ShortCutKeyInfo info)
        {
            switch (info.func)
            {
                case ShortCutKey.enmContent.H:
                    if (pnlDataEditor.Data[cursor.Index] == WaitCHCS)
                    {
                        cursor.Editting = false;
                        if (cursor.isInsMode)
                        {
                            pnlDataEditor.Data[cursor.Index] = 0x82;

                            UndoRedoManager.Execute(
                                new SysExInsertCommand(
                                    pnlDataEditor,
                                    cursor,
                                    cursor.InsertStartIndex,
                                    cursor.InsertOldData!,
                                    (byte[])pnlDataEditor.Data.Clone()));

                            pnlDataEditor.Invalidate();
                            return true;
                        }

                        SetSpecialCode(0x82, cursor.OldValue);
                    }
                    else
                    {
                        if (cursor.isInsMode)
                        {
                            pnlDataEditor.Data =
                                (byte[])cursor.InsertOldData!.Clone();

                            cursor.Index =
                                cursor.InsertStartIndex;
                        }
                        else
                        {
                            pnlDataEditor.Data[cursor.Index]
                                = cursor.OldValue;
                        }

                        cursor.Editting = false;

                        WinApi.Beep();
                        pnlDataEditor.Invalidate();

                        return true;
                    }
                    return false;
                case ShortCutKey.enmContent.SS:
                    if (pnlDataEditor.Data[cursor.Index] == WaitCHCS)
                    {
                        cursor.Editting = false;
                        if (cursor.isInsMode)
                        {
                            pnlDataEditor.Data[cursor.Index] = 0x83;

                            UndoRedoManager.Execute(
                                new SysExInsertCommand(
                                    pnlDataEditor,
                                    cursor,
                                    cursor.InsertStartIndex,
                                    cursor.InsertOldData!,
                                    (byte[])pnlDataEditor.Data.Clone()));

                            pnlDataEditor.Invalidate();
                            return true;
                        }

                        SetSpecialCode(0x83, cursor.OldValue);
                    }
                    else
                    {
                        if (cursor.isInsMode)
                        {
                            pnlDataEditor.Data =
                                (byte[])cursor.InsertOldData!.Clone();

                            cursor.Index =
                                cursor.InsertStartIndex;
                        }
                        else
                        {
                            pnlDataEditor.Data[cursor.Index]
                                = cursor.OldValue;
                        }

                        cursor.Editting = false;

                        WinApi.Beep();
                        pnlDataEditor.Invalidate();

                        return true;
                    }
                    return false;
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
                                (pnlDataEditor.Data[cursor.Index] << 4)
                                + n
                            );

                        if (newValue > 0x84 && newValue != 0xF0 && newValue != 0xF7)
                        {
                            pnlDataEditor.Data =
                                (byte[])cursor.InsertOldData!.Clone();

                            cursor.Index =
                                cursor.InsertStartIndex;

                            cursor.Editting = false;

                            WinApi.Beep();

                            pnlDataEditor.Invalidate();
                            return false;
                        }

                        pnlDataEditor.Data[cursor.Index]
                            = newValue;

                        UndoRedoManager.Execute(
                            new SysExInsertCommand(
                                pnlDataEditor,
                                cursor,
                                cursor.InsertStartIndex,
                                cursor.InsertOldData!,
                                (byte[])pnlDataEditor.Data.Clone()));
                        Debug.WriteLine(UndoRedoManager.GetDebugInfo());

                        cursor.Editting = false;

                        pnlDataEditor.Invalidate();
                        return true;
                    }

                    cursor.Editting = false;
                    n = (int)info.func - (int)ShortCutKey.enmContent.Num0;
                    newValue = (byte)
                    (
                        (pnlDataEditor.Data[cursor.Index] << 4)
                        + n
                    );

                    if (newValue > 0x84 && newValue != 0xF0 && newValue != 0xF7)
                    {
                        pnlDataEditor.Data[cursor.Index] = cursor.OldValue;

                        WinApi.Beep();
                        pnlDataEditor.Invalidate();

                        return false;
                    }

                    UndoRedoManager.Execute(
                        new SysExByteChangeCommand(
                            pnlDataEditor,
                            cursor,
                            cursor.Index,
                            cursor.OldValue,
                            newValue,
                            cursor.Index,
                            cursor.Index + 1));
                    Debug.WriteLine(UndoRedoManager.GetDebugInfo());
                    pnlDataEditor.Invalidate();
                    return true;
                case ShortCutKey.enmContent.Enter:
                case ShortCutKey.enmContent.Space:
                case ShortCutKey.enmContent.Tab:
                case ShortCutKey.enmContent.Right:
                    byte newValue1;
                    if (cursor.isInsMode)
                    {
                        newValue1 = (byte)(pnlDataEditor.Data[cursor.Index]);
                        pnlDataEditor.Data[cursor.Index] = newValue1;

                        UndoRedoManager.Execute(
                            new SysExInsertCommand(
                                pnlDataEditor,
                                cursor,
                                cursor.InsertStartIndex,
                                cursor.InsertOldData!,
                                (byte[])pnlDataEditor.Data.Clone()));
                        Debug.WriteLine(UndoRedoManager.GetDebugInfo());

                        cursor.Editting = false;

                        pnlDataEditor.Invalidate();
                        return true;
                    }

                    cursor.Editting = false;
                    newValue1 = (byte)(pnlDataEditor.Data[cursor.Index]);

                    UndoRedoManager.Execute(
                        new SysExByteChangeCommand(
                            pnlDataEditor,
                            cursor,
                            cursor.Index,
                            cursor.OldValue,
                            newValue1,
                            cursor.Index,
                            cursor.Index + 1));
                    Debug.WriteLine(UndoRedoManager.GetDebugInfo());
                    pnlDataEditor.Invalidate();
                    return true;

                default:
                    if (cursor.isInsMode)
                    {
                        pnlDataEditor.Data =
                            (byte[])cursor.InsertOldData!.Clone();

                        cursor.Index =
                            cursor.InsertStartIndex;
                    }
                    else
                    {
                        pnlDataEditor.Data[cursor.Index]
                            = cursor.OldValue;
                    }

                    cursor.Editting = false;

                    if (info.func != ShortCutKey.enmContent.DeleteEvent
                        && info.func != ShortCutKey.enmContent.BackSpace
                        && info.func != ShortCutKey.enmContent.Escape
                        && info.func != ShortCutKey.enmContent.Left
                        )
                        WinApi.Beep();

                    pnlDataEditor.Invalidate();
                    return true;

            }
        }





        private bool HasChanges()
        {
            return treeModified || IsModified();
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

        private void InsertOrReplaceSpecialCode(byte code)
        {
            cursor.ClearSelection();
            if (cursor.isInsMode)
            {
                cursor.InsertStartIndex =
                    cursor.Index;

                cursor.InsertOldData =
                    (byte[])pnlDataEditor.Data.Clone();

                var lst =
                    pnlDataEditor.Data.ToList();

                int pos =
                    Math.Min(
                        cursor.Index,
                        pnlDataEditor.Data.Length);

                lst.Insert(
                    pos,
                    code);

                pnlDataEditor.Data =
                    lst.ToArray();

                UndoRedoManager.Execute(
                    new SysExInsertCommand(
                        pnlDataEditor,
                        cursor,
                        cursor.InsertStartIndex,
                        cursor.InsertOldData,
                        (byte[])pnlDataEditor.Data.Clone()));

                pnlDataEditor.Invalidate();

                return;
            }

            SetSpecialCode(code);
        }

        private void SetSpecialCode(byte code, byte oldValue)
        {
            if (cursor.Index >= pnlDataEditor.Data.Length)
                return;

            UndoRedoManager.Execute(
                new SysExByteChangeCommand(
                    pnlDataEditor,
                    cursor,
                    cursor.Index,
                    oldValue,
                    code,
                    cursor.Index,
                    cursor.Index + 1));

            pnlDataEditor.Invalidate();
        }

        private void SetSpecialCode(byte code)
        {
            if (cursor.Index >= pnlDataEditor.Data.Length)
            {
                cursor.InsertStartIndex =
                    cursor.Index;

                cursor.InsertOldData =
                    (byte[])pnlDataEditor.Data.Clone();

                var lst = pnlDataEditor.Data.ToList();
                lst.Add(code);

                pnlDataEditor.Data = lst.ToArray();

                UndoRedoManager.Execute(
                    new SysExInsertCommand(
                        pnlDataEditor,
                        cursor,
                        cursor.InsertStartIndex,
                        cursor.InsertOldData,
                        (byte[])pnlDataEditor.Data.Clone()));

                pnlDataEditor.Invalidate();

                return;
            }

            var oldValue =
                pnlDataEditor.Data[cursor.Index];

            UndoRedoManager.Execute(
                new SysExByteChangeCommand(
                    pnlDataEditor,
                    cursor,
                    cursor.Index,
                    oldValue,
                    code,
                    cursor.Index,
                    cursor.Index + 1));

            pnlDataEditor.Invalidate();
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
                if (cursor.Index >= pnlDataEditor.Data.Length)
                    return false;

                Clipboard.SetText(
                    ToClipboardToken(
                        pnlDataEditor.Data[cursor.Index]));

                return true;
            }

            var data =
                pnlDataEditor.Data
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
            //if (currentItem == null)
            //    return false;

            //return
            //    tbSysExName.Text != currentItem.Name
            //    || !currentItem.Data.SequenceEqual(
            //        pnlData1.Data);

            if (srcItem == null)
                return false;

            return
                tbSysExName.Text != srcItem.Name
                || !srcItem.Data.SequenceEqual(
                    pnlDataEditor.Data);
        }

        private DialogResult ConfirmSaveCurrentItem()
        {
            if (!HasChanges())
                return DialogResult.No;

            var r = Remcoposer64.Common.CenteredMessageBox.Show(this,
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

        private void SetEventAndCloseWindow()
        {
            this.Close();
        }

        private void DecideNode(TreeNode node)
        {
            if (node?.Tag is not SysExItem item) return;

            //if (IsModified())
            //{
            //    var r = MessageBox.Show(
            //        "Discard current edit and load another SysEx?",
            //        "SysEx Editor",
            //        MessageBoxButtons.YesNo,
            //        MessageBoxIcon.Question);
            //    if (r != DialogResult.Yes)
            //        return;
            //}

            SelectItem(item, node);
            UndoRedoManager.Execute(
                new SysExLoadCommand(
                    tbSysExName,
                    pnlDataEditor,
                    tbSysExName.Text,
                    pnlDataEditor.Data,
                    item.Name,
                    item.Data));
            Debug.WriteLine(UndoRedoManager.GetDebugInfo());
            Debug.WriteLine(workSysEx);
        }


        private void LoadItem(SysExItem item, TreeNode node)
        {
            SelectItem(item, node);

            DisplayItem(item);
        }

        private void SelectItem(SysExItem item, TreeNode node)
        {
            currentItem = item;
            currentNode = node;
        }

        private void DisplayItem(SysExItem item)
        {
            tbSysExName.Text = item.Name;
            pnlDataEditor.Data = (byte[])item.Data.Clone();
        }

        private void SaveCurrentItem()
        {
            if (treeView1.SelectedNode.Tag is SysExFolder)
            {
                // フォルダ選択中のアップデートの場合は
                // そのフォルダ直下に新規でノードを追加する処理とする
                tsmiRegistSysEx_Click(null, null);
                return;
            }

            // 起動直後はcurrentItem/Nodeはnullなのでチェックしない
            //if (currentItem == null)
            //return;

            SysExItem targetItem = currentItem;
            TreeNode? targetNode = currentNode;

            // ツリー選択中のノードが編集中であるはずのノードと
            // 異なる場合は、上書きしてしまってよいか確認する
            if (treeView1.SelectedNode != currentNode)
            {
                string loaded =
                    currentNode?.Text ?? "(none)";

                string selected =
                    treeView1.SelectedNode?.Text ?? "(none)";

                var r = Remcoposer64.Common.CenteredMessageBox.Show(this,
                    $"Loaded:\r\n   {loaded}\r\n" +
                    $"Selected:\r\n   {selected}\r\n\r\n" +
                    $"The selected node differs from the loaded SysEx.\r\n" +
                    $"Update the selected SysEx instead?",
                    "SysEx Editor",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (r != DialogResult.Yes)
                    return;

                if (treeView1.SelectedNode?.Tag
                    is not SysExItem selectedItem)
                {
                    WinApi.Beep();
                    return;
                }

                targetItem = selectedItem;
                targetNode = treeView1.SelectedNode;
            }

            UndoRedoManager.Execute(
                new SysExUpdateCommand(
                    targetItem,
                    tbSysExName,
                    pnlDataEditor,
                    targetNode,
                    targetItem.Name,
                    (byte[])targetItem.Data.Clone(),
                    tbSysExName.Text,
                    (byte[])pnlDataEditor.Data.Clone()));
            Debug.WriteLine(UndoRedoManager.GetDebugInfo());


            currentItem = targetItem;
            currentNode = targetNode;

            treeModified = true;
        }


        public static class DisplayLetterGenerator
        {
            public static byte[] Make(string text, bool isGS)
            {
                if (text.Length > 32)
                {
                    text = text[..32];
                }
                byte[] txt = new byte[32];
                Encoding.ASCII.GetBytes(text).CopyTo(txt, 0);

                return isGS
                    ? MakeGS(txt)
                    : MakeXG(txt);
            }

            public static (string msg, bool isGS) Make(byte[] dat)
            {
                string msg = "";
                bool isGS = true;

                // データが不正な場合(SysExではない場合)は空文字を返す
                if (dat == null || dat.Length < 5 || dat[0] != 0xf0 || dat[dat.Length - 1] != 0xf7)
                    return (msg, isGS);

                int ptr = 0;
                // GSかXGか判定
                if (dat[1] == 0x41 && dat[2] == 0x10 && dat[3] == 0x45 && dat[4] == 0x12)
                {
                    isGS = true;
                    ptr = 5;
                    if (dat.Length > 5 && dat[5] == 0x83) ptr++;// 0x83:Clear Sumがある場合は除外する
                }
                else if (dat[1] == 0x43 && dat[2] == 0x10 && dat[3] == 0x4C)
                {
                    isGS = false;
                    ptr = 4;
                }
                else return (msg, isGS);

                // addressを取得
                if (dat.Length < ptr + 3) return (msg, isGS);
                int adr = (dat[ptr++] << 16) + (dat[ptr++] << 8) + dat[ptr++];

                // address チェック
                if (isGS && (adr < 0x10_00_00 || adr > 0x10_00_1F)) return (msg, isGS);
                else if (!isGS && (adr < 0x06_00_00 || adr > 0x06_00_1F)) return (msg, isGS);

                // 何文字目かを取得する
                adr = adr - (isGS ? 0x10_00_00 : 0x06_00_00);

                // 文字数を取得する
                int len = dat.Length - 1; // 0xf7を除外する
                if (isGS && dat[len - 1] == 0x84) len--;// 0x84:Set Sumがある場合は除外する
                len -= ptr;
                if (len > 32 - adr) len = 32 - adr;
                if (len < 0) return (msg, isGS);

                // 文字列を取得する
                msg = Encoding.ASCII.GetString(dat, ptr, len).TrimEnd('\0');
                // 文字列の先頭に空白を追加する
                msg = msg.PadLeft(msg.Length + adr, ' ');

                return (msg, isGS);
            }

            private static byte[] MakeGS(byte[] txt)
            {
                List<byte> buf = [];

                buf.Add(0xF0);
                buf.Add(0x41);
                buf.Add(0x10);
                buf.Add(0x45);
                buf.Add(0x12);

                buf.Add(0x83);// 0x83:Clear Sum

                buf.Add(0x10); // 10 00 00 : Displayed letter
                buf.Add(0x00);
                buf.Add(0x00);

                buf.AddRange(txt);

                buf.Add(0x84);// 0x84:Set Sum

                buf.Add(0xF7);

                return buf.ToArray();
            }

            private static byte[] MakeXG(byte[] txt)
            {
                List<byte> buf = [];

                buf.Add(0xF0);
                buf.Add(0x43);
                // Device
                buf.Add(0x10);
                // XG Parameter Change
                buf.Add(0x4C);

                buf.Add(0x06); // 06 00 00 : Displayed letter
                buf.Add(0x00);
                buf.Add(0x00);

                buf.AddRange(txt);

                buf.Add(0xF7);

                return buf.ToArray();
            }

        }

        /// <summary>
        /// 編集画面を切り替える
        /// </summary>
        private void ChangeActivePanel(int v)
        {
            ToolStripButton[] buttons = { tsbDisplayLetter, tsbGSLCDPatternEditor, tsb8850LCDPatternEditor, tsbXGLCDPatternEditor };
            Panel[] panels = { panel1, panel2, panel3, panel4 };
            bool check = buttons[v].Checked;
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i].Checked = v == i ? check : false;
                panels[i].Visible = false;
            }

            v = check ? v : 0;
            Panel pnl = panels[v];
            pnl.Visible = true;
            pnl.Location = new Point(0, 32);
            pnl.Size = new Size(splitContainer1.Panel2.ClientSize.Width, splitContainer1.Panel2.ClientSize.Height - 32);

            activePanel = v;
        }

        private void tbPage_KeyPress(object sender, KeyPressEventArgs e)
        {
            pnlpGSLCD.Edit = true;
            // BackSpaceなどの制御文字は許可
            if (char.IsControl(e.KeyChar))
                return;

            // 数字以外は禁止
            if (e.KeyChar < '0' || e.KeyChar > '9')
            {
                e.Handled = true;
                return;
            }

            // 入力後の文字列を生成
            string text = tbPage.Text
                .Remove(tbPage.SelectionStart, tbPage.SelectionLength)
                .Insert(tbPage.SelectionStart, e.KeyChar.ToString());

            // 1～10以外は禁止
            if (!int.TryParse(text, out int value)
                || value < 1 || value > 10)
            {
                e.Handled = true;
            }
        }
    }
}