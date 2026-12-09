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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SysExEditorForm));
            label1 = new Label();
            btnSetEvent = new Button();
            splitContainer1 = new SplitContainer();
            treeView1 = new TreeView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            tsmiAddFolder = new ToolStripMenuItem();
            tsmiDeleteFolder = new ToolStripMenuItem();
            tsmiRegistSysEx = new ToolStripMenuItem();
            tsmiDeleteSysEx = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            tsmiSetEvent = new ToolStripMenuItem();
            btnUpdate = new Button();
            tbSysExName = new TextBox();
            pnlData1 = new pnlData();
            btnCH = new Button();
            btnVL = new Button();
            btnGT = new Button();
            btnSS = new Button();
            btnCS = new Button();
            toolStripContainer1 = new ToolStripContainer();
            statusStrip1 = new StatusStrip();
            tsslStatus = new ToolStripStatusLabel();
            toolStrip1 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            tsbDisplayLetter = new ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            contextMenuStrip1.SuspendLayout();
            toolStripContainer1.BottomToolStripPanel.SuspendLayout();
            toolStripContainer1.ContentPanel.SuspendLayout();
            toolStripContainer1.TopToolStripPanel.SuspendLayout();
            toolStripContainer1.SuspendLayout();
            statusStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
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
            btnSetEvent.Location = new Point(100, 288);
            btnSetEvent.Name = "btnSetEvent";
            btnSetEvent.Size = new Size(75, 23);
            btnSetEvent.TabIndex = 1;
            btnSetEvent.Text = "Set event";
            btnSetEvent.UseVisualStyleBackColor = true;
            btnSetEvent.Visible = false;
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
            treeView1.Size = new Size(167, 279);
            treeView1.TabIndex = 0;
            treeView1.AfterLabelEdit += treeView1_AfterLabelEdit;
            treeView1.NodeMouseClick += treeView1_NodeMouseClick;
            treeView1.NodeMouseDoubleClick += treeView1_NodeMouseDoubleClick;
            treeView1.KeyPress += treeView1_KeyPress;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { tsmiAddFolder, tsmiDeleteFolder, tsmiRegistSysEx, tsmiDeleteSysEx, toolStripSeparator1, tsmiSetEvent });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(149, 120);
            contextMenuStrip1.Opening += contextMenuStrip1_Opening;
            // 
            // tsmiAddFolder
            // 
            tsmiAddFolder.Name = "tsmiAddFolder";
            tsmiAddFolder.Size = new Size(148, 22);
            tsmiAddFolder.Text = "Add Folder";
            tsmiAddFolder.Click += tsmiAddFolder_Click;
            // 
            // tsmiDeleteFolder
            // 
            tsmiDeleteFolder.Name = "tsmiDeleteFolder";
            tsmiDeleteFolder.Size = new Size(148, 22);
            tsmiDeleteFolder.Text = "Delete Folder";
            tsmiDeleteFolder.Click += tsmiDeleteFolder_Click;
            // 
            // tsmiRegistSysEx
            // 
            tsmiRegistSysEx.Name = "tsmiRegistSysEx";
            tsmiRegistSysEx.Size = new Size(148, 22);
            tsmiRegistSysEx.Text = "Register SysEx";
            tsmiRegistSysEx.Click += tsmiRegistSysEx_Click;
            // 
            // tsmiDeleteSysEx
            // 
            tsmiDeleteSysEx.Name = "tsmiDeleteSysEx";
            tsmiDeleteSysEx.Size = new Size(148, 22);
            tsmiDeleteSysEx.Text = "Delete SysEx";
            tsmiDeleteSysEx.Click += tsmiDeleteSysEx_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(145, 6);
            // 
            // tsmiSetEvent
            // 
            tsmiSetEvent.Name = "tsmiSetEvent";
            tsmiSetEvent.Size = new Size(148, 22);
            tsmiSetEvent.Text = "Set event";
            tsmiSetEvent.Click += tsmiSetEvent_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnUpdate.Location = new Point(3, 288);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(96, 23);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update SysEx";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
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
            pnlData1.Size = new Size(360, 250);
            pnlData1.TabIndex = 2;
            pnlData1.TabStop = true;
            // 
            // btnCH
            // 
            btnCH.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCH.Location = new Point(187, 288);
            btnCH.Name = "btnCH";
            btnCH.Size = new Size(40, 23);
            btnCH.TabIndex = 7;
            btnCH.Text = "Ch";
            btnCH.UseVisualStyleBackColor = true;
            btnCH.Click += btnCH_Click;
            // 
            // btnVL
            // 
            btnVL.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVL.Location = new Point(141, 288);
            btnVL.Name = "btnVL";
            btnVL.Size = new Size(40, 23);
            btnVL.TabIndex = 6;
            btnVL.Text = "Vl";
            btnVL.UseVisualStyleBackColor = true;
            btnVL.Click += btnVL_Click;
            // 
            // btnGT
            // 
            btnGT.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnGT.Location = new Point(95, 288);
            btnGT.Name = "btnGT";
            btnGT.Size = new Size(40, 23);
            btnGT.TabIndex = 5;
            btnGT.Text = "GT";
            btnGT.UseVisualStyleBackColor = true;
            btnGT.Click += btnGT_Click;
            // 
            // btnSS
            // 
            btnSS.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSS.Location = new Point(49, 288);
            btnSS.Name = "btnSS";
            btnSS.Size = new Size(40, 23);
            btnSS.TabIndex = 4;
            btnSS.Text = "SS";
            btnSS.UseVisualStyleBackColor = true;
            btnSS.Click += btnSS_Click;
            // 
            // btnCS
            // 
            btnCS.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnCS.Location = new Point(3, 288);
            btnCS.Name = "btnCS";
            btnCS.Size = new Size(40, 23);
            btnCS.TabIndex = 3;
            btnCS.Text = "CS";
            btnCS.UseVisualStyleBackColor = true;
            btnCS.Click += btnCS_Click;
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
            // toolStripContainer1.TopToolStripPanel
            // 
            toolStripContainer1.TopToolStripPanel.Controls.Add(toolStrip1);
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
            // toolStrip1
            // 
            toolStrip1.Dock = DockStyle.None;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripLabel1, tsbDisplayLetter });
            toolStrip1.Location = new Point(3, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(63, 25);
            toolStrip1.TabIndex = 0;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(28, 22);
            toolStripLabel1.Text = "LCD";
            // 
            // tsbDisplayLetter
            // 
            tsbDisplayLetter.DisplayStyle = ToolStripItemDisplayStyle.Image;
            tsbDisplayLetter.Image = (Image)resources.GetObject("tsbDisplayLetter.Image");
            tsbDisplayLetter.ImageTransparentColor = Color.Magenta;
            tsbDisplayLetter.Name = "tsbDisplayLetter";
            tsbDisplayLetter.Size = new Size(23, 22);
            tsbDisplayLetter.Text = "Add Display Letter SysEx";
            tsbDisplayLetter.Click += tsbDisplayLetter_Click;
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
            FormClosing += SysExEditorForm_FormClosing;
            Shown += SysExEditorForm_Shown;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            contextMenuStrip1.ResumeLayout(false);
            toolStripContainer1.BottomToolStripPanel.ResumeLayout(false);
            toolStripContainer1.BottomToolStripPanel.PerformLayout();
            toolStripContainer1.ContentPanel.ResumeLayout(false);
            toolStripContainer1.TopToolStripPanel.ResumeLayout(false);
            toolStripContainer1.TopToolStripPanel.PerformLayout();
            toolStripContainer1.ResumeLayout(false);
            toolStripContainer1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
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
        private ToolStripMenuItem tsmiRegistSysEx;
        private ToolStripMenuItem tsmiDeleteSysEx;
        private ToolStripMenuItem tsmiSetEvent;
        private pnlData pnlData1;
        private Button btnCH;
        private Button btnVL;
        private TextBox tbSysExName;
        private ToolStripContainer toolStripContainer1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel tsslStatus;
        private ToolStripMenuItem tsmiAddFolder;
        private ToolStripMenuItem tsmiDeleteFolder;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
        private ToolStripButton tsbDisplayLetter;
    }
}