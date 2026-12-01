using Remcoposer64.Common;

namespace Remcoposer64.SysExEditorPanel
{
    partial class SysExEditorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            TreeNode treeNode1 = new TreeNode("GM Reset");
            SysExItem sysExItem1 = new SysExItem();
            TreeNode treeNode2 = new TreeNode("GS Reset");
            SysExItem sysExItem2 = new SysExItem();
            TreeNode treeNode3 = new TreeNode("XG Reset");
            SysExItem sysExItem3 = new SysExItem();
            TreeNode treeNode4 = new TreeNode("Reset", new TreeNode[] { treeNode1, treeNode2, treeNode3 });
            TreeNode treeNode5 = new TreeNode("Sample SysEx 1");
            SysExItem sysExItem4 = new SysExItem();
            TreeNode treeNode6 = new TreeNode("Sample SysEx 2");
            SysExItem sysExItem5 = new SysExItem();
            TreeNode treeNode7 = new TreeNode("Sample SysEx 3");
            SysExItem sysExItem6 = new SysExItem();
            TreeNode treeNode8 = new TreeNode("Samples", new TreeNode[] { treeNode5, treeNode6, treeNode7 });
            TreeNode treeNode9 = new TreeNode("User SysEx");
            SysExItem sysExItem7 = new SysExItem();
            TreeNode treeNode10 = new TreeNode("SysEx", new TreeNode[] { treeNode4, treeNode8, treeNode9 });
            label1 = new Label();
            btnSetEvent = new Button();
            splitContainer1 = new SplitContainer();
            treeView1 = new TreeView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            addSysExToolStripMenuItem = new ToolStripMenuItem();
            deleteSysExToolStripMenuItem = new ToolStripMenuItem();
            setEventToolStripMenuItem = new ToolStripMenuItem();
            tbSysExName = new TextBox();
            pnlData1 = new pnlData();
            btnCH = new Button();
            btnVL = new Button();
            btnGT = new Button();
            btnSS = new Button();
            btnCS = new Button();
            btnUpdate = new Button();
            toolStripContainer1 = new ToolStripContainer();
            statusStrip1 = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            toolStripContainer1.BottomToolStripPanel.SuspendLayout();
            toolStripContainer1.ContentPanel.SuspendLayout();
            toolStripContainer1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 6);
            label1.Name = "label1";
            label1.Size = new Size(76, 15);
            label1.TabIndex = 0;
            label1.Text = "SysEx Name :";
            // 
            // btnSetEvent
            // 
            btnSetEvent.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSetEvent.Location = new Point(5, 288);
            btnSetEvent.Name = "btnSetEvent";
            btnSetEvent.Size = new Size(75, 23);
            btnSetEvent.TabIndex = 1;
            btnSetEvent.Text = "Set event";
            btnSetEvent.UseVisualStyleBackColor = true;
            btnSetEvent.Click += btnSetEvent_Click;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(treeView1);
            splitContainer1.Panel1.Controls.Add(btnSetEvent);
            splitContainer1.Panel1.Controls.Add(btnUpdate);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tbSysExName);
            splitContainer1.Panel2.Controls.Add(pnlData1);
            splitContainer1.Panel2.Controls.Add(btnCH);
            splitContainer1.Panel2.Controls.Add(btnVL);
            splitContainer1.Panel2.Controls.Add(btnGT);
            splitContainer1.Panel2.Controls.Add(btnSS);
            splitContainer1.Panel2.Controls.Add(btnCS);
            splitContainer1.Panel2.Controls.Add(label1);
            splitContainer1.Size = new Size(544, 314);
            splitContainer1.SplitterDistance = 174;
            splitContainer1.TabIndex = 0;
            // 
            // treeView1
            // 
            treeView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            treeView1.ContextMenuStrip = contextMenuStrip1;
            treeView1.LabelEdit = true;
            treeView1.Location = new Point(3, 3);
            treeView1.Name = "treeView1";
            treeNode1.Name = "ノード4";
            sysExItem1.HexString = "";
            sysExItem1.Name = "";
            treeNode1.Tag = sysExItem1;
            treeNode1.Text = "GM Reset";
            treeNode2.Name = "ノード5";
            sysExItem2.HexString = "";
            sysExItem2.Name = "";
            treeNode2.Tag = sysExItem2;
            treeNode2.Text = "GS Reset";
            treeNode3.Name = "ノード6";
            sysExItem3.HexString = "";
            sysExItem3.Name = "";
            treeNode3.Tag = sysExItem3;
            treeNode3.Text = "XG Reset";
            treeNode4.Name = "ノード1";
            treeNode4.Text = "Reset";
            treeNode5.Name = "ノード7";
            sysExItem4.HexString = "";
            sysExItem4.Name = "";
            treeNode5.Tag = sysExItem4;
            treeNode5.Text = "Sample SysEx 1";
            treeNode6.Name = "ノード8";
            sysExItem5.HexString = "";
            sysExItem5.Name = "";
            treeNode6.Tag = sysExItem5;
            treeNode6.Text = "Sample SysEx 2";
            treeNode7.Name = "ノード9";
            sysExItem6.HexString = "";
            sysExItem6.Name = "";
            treeNode7.Tag = sysExItem6;
            treeNode7.Text = "Sample SysEx 3";
            treeNode8.Name = "ノード2";
            treeNode8.Text = "Samples";
            treeNode9.Name = "ノード3";
            sysExItem7.HexString = "";
            sysExItem7.Name = "";
            treeNode9.Tag = sysExItem7;
            treeNode9.Text = "User SysEx";
            treeNode10.Name = "ノード0";
            treeNode10.Text = "SysEx";
            treeView1.Nodes.AddRange(new TreeNode[] { treeNode10 });
            treeView1.Size = new Size(167, 250);
            treeView1.TabIndex = 0;
            treeView1.AfterLabelEdit += treeView1_AfterLabelEdit;
            treeView1.BeforeSelect += treeView1_BeforeSelect;
            treeView1.AfterSelect += treeView1_AfterSelect;
            treeView1.NodeMouseClick += treeView1_NodeMouseClick;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { addSysExToolStripMenuItem, deleteSysExToolStripMenuItem, setEventToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(140, 70);
            contextMenuStrip1.Opening += contextMenuStrip1_Opening;
            // 
            // addSysExToolStripMenuItem
            // 
            addSysExToolStripMenuItem.Name = "addSysExToolStripMenuItem";
            addSysExToolStripMenuItem.Size = new Size(139, 22);
            addSysExToolStripMenuItem.Text = "Add SysEx";
            addSysExToolStripMenuItem.Click += OnAddSysEx;
            // 
            // deleteSysExToolStripMenuItem
            // 
            deleteSysExToolStripMenuItem.Name = "deleteSysExToolStripMenuItem";
            deleteSysExToolStripMenuItem.Size = new Size(139, 22);
            deleteSysExToolStripMenuItem.Text = "Delete SysEx";
            deleteSysExToolStripMenuItem.Click += OnDeleteSysEx;
            // 
            // setEventToolStripMenuItem
            // 
            setEventToolStripMenuItem.Name = "setEventToolStripMenuItem";
            setEventToolStripMenuItem.Size = new Size(139, 22);
            setEventToolStripMenuItem.Text = "Set event";
            setEventToolStripMenuItem.Click += OnSetEvent;
            // 
            // tbSysExName
            // 
            tbSysExName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbSysExName.Location = new Point(85, 3);
            tbSysExName.Name = "tbSysExName";
            tbSysExName.Size = new Size(269, 23);
            tbSysExName.TabIndex = 1;
            // 
            // pnlData1
            // 
            pnlData1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlData1.Location = new Point(3, 32);
            pnlData1.Name = "pnlData1";
            pnlData1.Size = new Size(360, 221);
            pnlData1.TabIndex = 2;
            pnlData1.TabStop = true;
            // 
            // btnCH
            // 
            btnCH.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCH.Location = new Point(118, 288);
            btnCH.Name = "btnCH";
            btnCH.Size = new Size(109, 23);
            btnCH.TabIndex = 7;
            btnCH.Text = "CHannel value";
            btnCH.UseVisualStyleBackColor = true;
            btnCH.Click += btnCH_Click;
            // 
            // btnVL
            // 
            btnVL.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVL.Location = new Point(3, 288);
            btnVL.Name = "btnVL";
            btnVL.Size = new Size(109, 23);
            btnVL.TabIndex = 6;
            btnVL.Text = "VeLpcity value";
            btnVL.UseVisualStyleBackColor = true;
            btnVL.Click += btnVL_Click;
            // 
            // btnGT
            // 
            btnGT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGT.Location = new Point(233, 259);
            btnGT.Name = "btnGT";
            btnGT.Size = new Size(109, 23);
            btnGT.TabIndex = 5;
            btnGT.Text = "Gate Time value";
            btnGT.UseVisualStyleBackColor = true;
            btnGT.Click += btnGT_Click;
            // 
            // btnSS
            // 
            btnSS.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSS.Location = new Point(118, 259);
            btnSS.Name = "btnSS";
            btnSS.Size = new Size(109, 23);
            btnSS.TabIndex = 4;
            btnSS.Text = "Set Sum";
            btnSS.UseVisualStyleBackColor = true;
            btnSS.Click += btnSS_Click;
            // 
            // btnCS
            // 
            btnCS.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCS.Location = new Point(3, 259);
            btnCS.Name = "btnCS";
            btnCS.Size = new Size(109, 23);
            btnCS.TabIndex = 3;
            btnCS.Text = "Clear Sum";
            btnCS.UseVisualStyleBackColor = true;
            btnCS.Click += btnCS_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUpdate.Location = new Point(3, 259);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(96, 23);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update SysEx";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // toolStripContainer1
            // 
            // 
            // toolStripContainer1.BottomToolStripPanel
            // 
            toolStripContainer1.BottomToolStripPanel.Controls.Add(statusStrip1);
            // 
            // toolStripContainer1.ContentPanel
            // 
            toolStripContainer1.ContentPanel.Controls.Add(splitContainer1);
            toolStripContainer1.ContentPanel.Size = new Size(544, 314);
            toolStripContainer1.Dock = DockStyle.Fill;
            toolStripContainer1.Location = new Point(0, 0);
            toolStripContainer1.Name = "toolStripContainer1";
            toolStripContainer1.Size = new Size(544, 361);
            toolStripContainer1.TabIndex = 0;
            toolStripContainer1.Text = "toolStripContainer1";
            // 
            // statusStrip1
            // 
            statusStrip1.Dock = DockStyle.None;
            statusStrip1.Items.AddRange(new ToolStripItem[] { tsslStatus });
            statusStrip1.Location = new Point(0, 0);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(544, 22);
            statusStrip1.TabIndex = 0;
            // 
            // tsslStatus
            // 
            tsslStatus.Name = "tsslStatus";
            tsslStatus.Size = new Size(39, 17);
            tsslStatus.Text = "Ready";
            // 
            // SysExEditorForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 361);
            Controls.Add(toolStripContainer1);
            MinimumSize = new Size(560, 400);
            Name = "SysExEditorForm";
            Text = "SysEx Editor";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            contextMenuStrip1.ResumeLayout(false);
            toolStripContainer1.BottomToolStripPanel.ResumeLayout(false);
            toolStripContainer1.BottomToolStripPanel.PerformLayout();
            toolStripContainer1.ContentPanel.ResumeLayout(false);
            toolStripContainer1.ResumeLayout(false);
            toolStripContainer1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private Button btnSetEvent;
        private SplitContainer splitContainer1;
        private Button btnUpdate;
        private TreeView treeView1;
        private Button btnGT;
        private Button btnSS;
        private Button btnCS;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem addSysExToolStripMenuItem;
        private ToolStripMenuItem deleteSysExToolStripMenuItem;
        private ToolStripMenuItem setEventToolStripMenuItem;
        private pnlData pnlData1;
        private Button btnCH;
        private Button btnVL;
        private TextBox tbSysExName;
        private ToolStripContainer toolStripContainer1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tsslStatus;
    }
}