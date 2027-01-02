namespace Remcoposer64.App
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            menuStrip1 = new MenuStrip();
            tsmiFile = new ToolStripMenuItem();
            tsmiNewSequence = new ToolStripMenuItem();
            tsmiOpenSequenceFile = new ToolStripMenuItem();
            tsmiSaveSequenceFile = new ToolStripMenuItem();
            tsmiSaveAs = new ToolStripMenuItem();
            tsmiCloseSequenceFile = new ToolStripMenuItem();
            tsmiRecentFiles = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            tsmiExport = new ToolStripMenuItem();
            tsmiExportMid0 = new ToolStripMenuItem();
            tsmiExportMid1 = new ToolStripMenuItem();
            tsmiExportRcp = new ToolStripMenuItem();
            tsmiExportG36 = new ToolStripMenuItem();
            tsmiImport = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            tsmiExit = new ToolStripMenuItem();
            tsmiEdit = new ToolStripMenuItem();
            testToolStripMenuItem = new ToolStripMenuItem();
            tsmiTransport = new ToolStripMenuItem();
            tsmiPlay = new ToolStripMenuItem();
            tsmiStop = new ToolStripMenuItem();
            tsmiTool = new ToolStripMenuItem();
            tsmiSetting = new ToolStripMenuItem();
            tsmiWindow = new ToolStripMenuItem();
            tsmiOpenOpePanel = new ToolStripMenuItem();
            tsmiOpenInformation = new ToolStripMenuItem();
            tsmiOpenLogViewer = new ToolStripMenuItem();
            tsmiOpenVstiPalette = new ToolStripMenuItem();
            tsmiHelp = new ToolStripMenuItem();
            tsmiAbout = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            tsmiStatusLabel = new ToolStripStatusLabel();
            toolStrip1 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            tsbMIDIOut_A = new ToolStripButton();
            tsbMIDIOut_B = new ToolStripButton();
            tsbMIDIOut_C = new ToolStripButton();
            tsbMIDIOut_D = new ToolStripButton();
            tsbMIDIOut_E = new ToolStripButton();
            tsbMIDIOut_F = new ToolStripButton();
            tsbMIDIOut_G = new ToolStripButton();
            dockPanel1 = new WeifenLuo.WinFormsUI.Docking.DockPanel();
            vS2015DarkTheme1 = new WeifenLuo.WinFormsUI.Docking.VS2015DarkTheme();
            visualStudioToolStripExtender1 = new WeifenLuo.WinFormsUI.Docking.VisualStudioToolStripExtender(components);
            toolStripContainer1 = new ToolStripContainer();
            toolStrip2 = new ToolStrip();
            toolStripLabel2 = new ToolStripLabel();
            tsbTrackRow1 = new ToolStripButton();
            tsbTrackRow2 = new ToolStripButton();
            tsbTrackRow3 = new ToolStripButton();
            toolStrip3 = new ToolStrip();
            toolStripLabel3 = new ToolStripLabel();
            tsbSEFont8 = new ToolStripButton();
            tsbSEFont12 = new ToolStripButton();
            tsbSEFont16 = new ToolStripButton();
            timerScreen = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            toolStripContainer1.BottomToolStripPanel.SuspendLayout();
            toolStripContainer1.ContentPanel.SuspendLayout();
            toolStripContainer1.TopToolStripPanel.SuspendLayout();
            toolStripContainer1.SuspendLayout();
            toolStrip2.SuspendLayout();
            toolStrip3.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Dock = DockStyle.None;
            menuStrip1.Items.AddRange(new ToolStripItem[] { tsmiFile, tsmiEdit, tsmiTransport, tsmiTool, tsmiWindow, tsmiHelp });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // tsmiFile
            // 
            tsmiFile.DropDownItems.AddRange(new ToolStripItem[] { tsmiNewSequence, tsmiOpenSequenceFile, tsmiSaveSequenceFile, tsmiSaveAs, tsmiCloseSequenceFile, tsmiRecentFiles, toolStripSeparator1, tsmiExport, tsmiImport, toolStripSeparator2, tsmiExit });
            tsmiFile.Name = "tsmiFile";
            tsmiFile.Size = new Size(37, 20);
            tsmiFile.Text = "&File";
            tsmiFile.DropDownOpening += fileToolStripMenuItem_DropDownOpening;
            // 
            // tsmiNewSequence
            // 
            tsmiNewSequence.Name = "tsmiNewSequence";
            tsmiNewSequence.Size = new Size(175, 22);
            tsmiNewSequence.Text = "New Sequence file";
            tsmiNewSequence.Click += tsmiNewSequence_Click;
            // 
            // tsmiOpenSequenceFile
            // 
            tsmiOpenSequenceFile.Name = "tsmiOpenSequenceFile";
            tsmiOpenSequenceFile.Size = new Size(175, 22);
            tsmiOpenSequenceFile.Text = "Open Sequence file";
            tsmiOpenSequenceFile.Click += tsmiOpenSequenceFile_Click;
            // 
            // tsmiSaveSequenceFile
            // 
            tsmiSaveSequenceFile.Name = "tsmiSaveSequenceFile";
            tsmiSaveSequenceFile.Size = new Size(175, 22);
            tsmiSaveSequenceFile.Text = "Save Sequence file";
            tsmiSaveSequenceFile.Click += tsmiSaveSequenceFile_Click;
            // 
            // tsmiSaveAs
            // 
            tsmiSaveAs.Name = "tsmiSaveAs";
            tsmiSaveAs.Size = new Size(175, 22);
            tsmiSaveAs.Text = "Save As";
            // 
            // tsmiCloseSequenceFile
            // 
            tsmiCloseSequenceFile.Name = "tsmiCloseSequenceFile";
            tsmiCloseSequenceFile.Size = new Size(175, 22);
            tsmiCloseSequenceFile.Text = "Close Sequence file";
            tsmiCloseSequenceFile.Click += tsmiCloseSequenceFile_Click;
            // 
            // tsmiRecentFiles
            // 
            tsmiRecentFiles.Name = "tsmiRecentFiles";
            tsmiRecentFiles.Size = new Size(175, 22);
            tsmiRecentFiles.Text = "Recent files";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(172, 6);
            // 
            // tsmiExport
            // 
            tsmiExport.DropDownItems.AddRange(new ToolStripItem[] { tsmiExportMid0, tsmiExportMid1, tsmiExportRcp, tsmiExportG36 });
            tsmiExport.Name = "tsmiExport";
            tsmiExport.Size = new Size(175, 22);
            tsmiExport.Text = "Export";
            // 
            // tsmiExportMid0
            // 
            tsmiExportMid0.Name = "tsmiExportMid0";
            tsmiExportMid0.Size = new Size(154, 22);
            tsmiExportMid0.Text = ".mid (Format 0)";
            tsmiExportMid0.Click += tsmiExportMid0_Click;
            // 
            // tsmiExportMid1
            // 
            tsmiExportMid1.Name = "tsmiExportMid1";
            tsmiExportMid1.Size = new Size(154, 22);
            tsmiExportMid1.Text = ".mid (Format 1)";
            tsmiExportMid1.Click += tsmiExportMid1_Click;
            // 
            // tsmiExportRcp
            // 
            tsmiExportRcp.Name = "tsmiExportRcp";
            tsmiExportRcp.Size = new Size(154, 22);
            tsmiExportRcp.Text = ".rcp ";
            tsmiExportRcp.Click += tsmiExportRcp_Click;
            // 
            // tsmiExportG36
            // 
            tsmiExportG36.Name = "tsmiExportG36";
            tsmiExportG36.Size = new Size(154, 22);
            tsmiExportG36.Text = ".g36";
            tsmiExportG36.Click += tsmiExportG36_Click;
            // 
            // tsmiImport
            // 
            tsmiImport.Name = "tsmiImport";
            tsmiImport.Size = new Size(175, 22);
            tsmiImport.Text = "Import";
            tsmiImport.Click += tsmiImport_Click;
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(172, 6);
            // 
            // tsmiExit
            // 
            tsmiExit.Name = "tsmiExit";
            tsmiExit.Size = new Size(175, 22);
            tsmiExit.Text = "&Exit";
            tsmiExit.Click += tsmiExit_Click;
            // 
            // tsmiEdit
            // 
            tsmiEdit.DropDownItems.AddRange(new ToolStripItem[] { testToolStripMenuItem });
            tsmiEdit.Name = "tsmiEdit";
            tsmiEdit.Size = new Size(39, 20);
            tsmiEdit.Text = "&Edit";
            // 
            // testToolStripMenuItem
            // 
            testToolStripMenuItem.Name = "testToolStripMenuItem";
            testToolStripMenuItem.Size = new Size(93, 22);
            testToolStripMenuItem.Text = "test";
            testToolStripMenuItem.Click += testToolStripMenuItem_Click_1;
            // 
            // tsmiTransport
            // 
            tsmiTransport.DropDownItems.AddRange(new ToolStripItem[] { tsmiPlay, tsmiStop });
            tsmiTransport.Name = "tsmiTransport";
            tsmiTransport.Size = new Size(68, 20);
            tsmiTransport.Text = "Transport";
            // 
            // tsmiPlay
            // 
            tsmiPlay.Name = "tsmiPlay";
            tsmiPlay.Size = new Size(98, 22);
            tsmiPlay.Text = "&Play";
            tsmiPlay.Click += tsmiPlay_Click;
            // 
            // tsmiStop
            // 
            tsmiStop.Name = "tsmiStop";
            tsmiStop.Size = new Size(98, 22);
            tsmiStop.Text = "&Stop";
            tsmiStop.Click += tsmiStop_Click;
            // 
            // tsmiTool
            // 
            tsmiTool.DropDownItems.AddRange(new ToolStripItem[] { tsmiSetting });
            tsmiTool.Name = "tsmiTool";
            tsmiTool.Size = new Size(41, 20);
            tsmiTool.Text = "&Tool";
            // 
            // tsmiSetting
            // 
            tsmiSetting.Name = "tsmiSetting";
            tsmiSetting.Size = new Size(111, 22);
            tsmiSetting.Text = "Setting";
            tsmiSetting.Click += tsmiSetting_Click;
            // 
            // tsmiWindow
            // 
            tsmiWindow.DropDownItems.AddRange(new ToolStripItem[] { tsmiOpenOpePanel, tsmiOpenInformation, tsmiOpenLogViewer, tsmiOpenVstiPalette });
            tsmiWindow.Name = "tsmiWindow";
            tsmiWindow.Size = new Size(63, 20);
            tsmiWindow.Text = "&Window";
            // 
            // tsmiOpenOpePanel
            // 
            tsmiOpenOpePanel.Name = "tsmiOpenOpePanel";
            tsmiOpenOpePanel.Size = new Size(168, 22);
            tsmiOpenOpePanel.Text = "Open OpePanel";
            tsmiOpenOpePanel.Click += tsmiOpenOpePanel_Click;
            // 
            // tsmiOpenInformation
            // 
            tsmiOpenInformation.Name = "tsmiOpenInformation";
            tsmiOpenInformation.Size = new Size(168, 22);
            tsmiOpenInformation.Text = "Open Information";
            tsmiOpenInformation.Click += tsmiOpenInformation_Click;
            // 
            // tsmiOpenLogViewer
            // 
            tsmiOpenLogViewer.Name = "tsmiOpenLogViewer";
            tsmiOpenLogViewer.Size = new Size(168, 22);
            tsmiOpenLogViewer.Text = "Open LogViewer";
            tsmiOpenLogViewer.Click += tsmiOpenLogViewer_Click;
            // 
            // tsmiOpenVstiPalette
            // 
            tsmiOpenVstiPalette.Name = "tsmiOpenVstiPalette";
            tsmiOpenVstiPalette.Size = new Size(168, 22);
            tsmiOpenVstiPalette.Text = "Open VSTi Palette";
            tsmiOpenVstiPalette.Click += tsmiOpenVstiPalette_Click;
            // 
            // tsmiHelp
            // 
            tsmiHelp.DropDownItems.AddRange(new ToolStripItem[] { tsmiAbout });
            tsmiHelp.Name = "tsmiHelp";
            tsmiHelp.Size = new Size(44, 20);
            tsmiHelp.Text = "&Help";
            // 
            // tsmiAbout
            // 
            tsmiAbout.Name = "tsmiAbout";
            tsmiAbout.Size = new Size(107, 22);
            tsmiAbout.Text = "About";
            tsmiAbout.Click += tsmiAbout_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Dock = DockStyle.None;
            statusStrip1.Items.AddRange(new ToolStripItem[] { tsmiStatusLabel });
            statusStrip1.Location = new Point(0, 0);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 0;
            // 
            // tsmiStatusLabel
            // 
            tsmiStatusLabel.Name = "tsmiStatusLabel";
            tsmiStatusLabel.Size = new Size(0, 17);
            // 
            // toolStrip1
            // 
            toolStrip1.Dock = DockStyle.None;
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripLabel1, tsbMIDIOut_A, tsbMIDIOut_B, tsbMIDIOut_C, tsbMIDIOut_D, tsbMIDIOut_E, tsbMIDIOut_F, tsbMIDIOut_G });
            toolStrip1.Location = new Point(3, 24);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(223, 25);
            toolStrip1.TabIndex = 1;
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(50, 22);
            toolStripLabel1.Text = "MIDIout";
            // 
            // tsbMIDIOut_A
            // 
            tsbMIDIOut_A.CheckOnClick = true;
            tsbMIDIOut_A.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbMIDIOut_A.Image = (Image)resources.GetObject("tsbMIDIOut_A.Image");
            tsbMIDIOut_A.ImageTransparentColor = Color.Magenta;
            tsbMIDIOut_A.Name = "tsbMIDIOut_A";
            tsbMIDIOut_A.Size = new Size(23, 22);
            tsbMIDIOut_A.Text = "A";
            tsbMIDIOut_A.TextImageRelation = TextImageRelation.TextBeforeImage;
            tsbMIDIOut_A.Click += tsbMIDIOut_A_Click;
            // 
            // tsbMIDIOut_B
            // 
            tsbMIDIOut_B.CheckOnClick = true;
            tsbMIDIOut_B.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbMIDIOut_B.Image = (Image)resources.GetObject("tsbMIDIOut_B.Image");
            tsbMIDIOut_B.ImageTransparentColor = Color.Magenta;
            tsbMIDIOut_B.Name = "tsbMIDIOut_B";
            tsbMIDIOut_B.Size = new Size(23, 22);
            tsbMIDIOut_B.Text = "B";
            tsbMIDIOut_B.Click += tsbMIDIOut_B_Click;
            // 
            // tsbMIDIOut_C
            // 
            tsbMIDIOut_C.CheckOnClick = true;
            tsbMIDIOut_C.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbMIDIOut_C.Image = (Image)resources.GetObject("tsbMIDIOut_C.Image");
            tsbMIDIOut_C.ImageTransparentColor = Color.Magenta;
            tsbMIDIOut_C.Name = "tsbMIDIOut_C";
            tsbMIDIOut_C.Size = new Size(23, 22);
            tsbMIDIOut_C.Text = "C";
            tsbMIDIOut_C.Click += tsbMIDIOut_C_Click;
            // 
            // tsbMIDIOut_D
            // 
            tsbMIDIOut_D.CheckOnClick = true;
            tsbMIDIOut_D.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbMIDIOut_D.Image = (Image)resources.GetObject("tsbMIDIOut_D.Image");
            tsbMIDIOut_D.ImageTransparentColor = Color.Magenta;
            tsbMIDIOut_D.Name = "tsbMIDIOut_D";
            tsbMIDIOut_D.Size = new Size(23, 22);
            tsbMIDIOut_D.Text = "D";
            tsbMIDIOut_D.Click += tsbMIDIOut_D_Click;
            // 
            // tsbMIDIOut_E
            // 
            tsbMIDIOut_E.CheckOnClick = true;
            tsbMIDIOut_E.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbMIDIOut_E.Image = (Image)resources.GetObject("tsbMIDIOut_E.Image");
            tsbMIDIOut_E.ImageTransparentColor = Color.Magenta;
            tsbMIDIOut_E.Name = "tsbMIDIOut_E";
            tsbMIDIOut_E.Size = new Size(23, 22);
            tsbMIDIOut_E.Text = "E";
            tsbMIDIOut_E.Click += tsbMIDIOut_E_Click;
            // 
            // tsbMIDIOut_F
            // 
            tsbMIDIOut_F.CheckOnClick = true;
            tsbMIDIOut_F.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbMIDIOut_F.Image = (Image)resources.GetObject("tsbMIDIOut_F.Image");
            tsbMIDIOut_F.ImageTransparentColor = Color.Magenta;
            tsbMIDIOut_F.Name = "tsbMIDIOut_F";
            tsbMIDIOut_F.Size = new Size(23, 22);
            tsbMIDIOut_F.Text = "F";
            tsbMIDIOut_F.Click += tsbMIDIOut_F_Click;
            // 
            // tsbMIDIOut_G
            // 
            tsbMIDIOut_G.CheckOnClick = true;
            tsbMIDIOut_G.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbMIDIOut_G.Image = (Image)resources.GetObject("tsbMIDIOut_G.Image");
            tsbMIDIOut_G.ImageTransparentColor = Color.Magenta;
            tsbMIDIOut_G.Name = "tsbMIDIOut_G";
            tsbMIDIOut_G.Size = new Size(23, 22);
            tsbMIDIOut_G.Text = "G";
            tsbMIDIOut_G.Click += tsbMIDIOut_G_Click;
            // 
            // dockPanel1
            // 
            dockPanel1.Dock = DockStyle.Fill;
            dockPanel1.Location = new Point(0, 0);
            dockPanel1.Name = "dockPanel1";
            dockPanel1.Size = new Size(800, 467);
            dockPanel1.TabIndex = 4;
            dockPanel1.ActiveDocumentChanged += dockPanel1_ActiveDocumentChanged;
            dockPanel1.ActiveContentChanged += dockPanel1_ActiveContentChanged;
            dockPanel1.DragDrop += dockPanel1_DragDrop;
            dockPanel1.DragEnter += dockPanel1_DragEnter;
            // 
            // visualStudioToolStripExtender1
            // 
            visualStudioToolStripExtender1.DefaultRenderer = null;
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
            toolStripContainer1.ContentPanel.Controls.Add(dockPanel1);
            toolStripContainer1.ContentPanel.Size = new Size(800, 467);
            toolStripContainer1.Dock = DockStyle.Fill;
            toolStripContainer1.Location = new Point(0, 0);
            toolStripContainer1.Name = "toolStripContainer1";
            toolStripContainer1.Size = new Size(800, 538);
            toolStripContainer1.TabIndex = 5;
            toolStripContainer1.Text = "toolStripContainer1";
            // 
            // toolStripContainer1.TopToolStripPanel
            // 
            toolStripContainer1.TopToolStripPanel.Controls.Add(menuStrip1);
            toolStripContainer1.TopToolStripPanel.Controls.Add(toolStrip1);
            toolStripContainer1.TopToolStripPanel.Controls.Add(toolStrip2);
            toolStripContainer1.TopToolStripPanel.Controls.Add(toolStrip3);
            // 
            // toolStrip2
            // 
            toolStrip2.Dock = DockStyle.None;
            toolStrip2.Items.AddRange(new ToolStripItem[] { toolStripLabel2, tsbTrackRow1, tsbTrackRow2, tsbTrackRow3 });
            toolStrip2.Location = new Point(229, 24);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(138, 25);
            toolStrip2.TabIndex = 2;
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(57, 22);
            toolStripLabel2.Text = "TrackRow";
            // 
            // tsbTrackRow1
            // 
            tsbTrackRow1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbTrackRow1.Image = (Image)resources.GetObject("tsbTrackRow1.Image");
            tsbTrackRow1.ImageTransparentColor = Color.Magenta;
            tsbTrackRow1.Name = "tsbTrackRow1";
            tsbTrackRow1.Size = new Size(23, 22);
            tsbTrackRow1.Text = "1";
            tsbTrackRow1.Click += tsbTrackRow1_Click;
            // 
            // tsbTrackRow2
            // 
            tsbTrackRow2.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbTrackRow2.Image = (Image)resources.GetObject("tsbTrackRow2.Image");
            tsbTrackRow2.ImageTransparentColor = Color.Magenta;
            tsbTrackRow2.Name = "tsbTrackRow2";
            tsbTrackRow2.Size = new Size(23, 22);
            tsbTrackRow2.Text = "2";
            tsbTrackRow2.Click += tsbTrackRow2_Click;
            // 
            // tsbTrackRow3
            // 
            tsbTrackRow3.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbTrackRow3.Image = (Image)resources.GetObject("tsbTrackRow3.Image");
            tsbTrackRow3.ImageTransparentColor = Color.Magenta;
            tsbTrackRow3.Name = "tsbTrackRow3";
            tsbTrackRow3.Size = new Size(23, 22);
            tsbTrackRow3.Text = "3";
            tsbTrackRow3.Click += tsbTrackRow3_Click;
            // 
            // toolStrip3
            // 
            toolStrip3.Dock = DockStyle.None;
            toolStrip3.Items.AddRange(new ToolStripItem[] { toolStripLabel3, tsbSEFont8, tsbSEFont12, tsbSEFont16 });
            toolStrip3.Location = new Point(368, 24);
            toolStrip3.Name = "toolStrip3";
            toolStrip3.Size = new Size(220, 25);
            toolStrip3.TabIndex = 3;
            // 
            // toolStripLabel3
            // 
            toolStripLabel3.Name = "toolStripLabel3";
            toolStripLabel3.Size = new Size(108, 22);
            toolStripLabel3.Text = "StepEditor FontSize";
            // 
            // tsbSEFont8
            // 
            tsbSEFont8.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbSEFont8.Image = (Image)resources.GetObject("tsbSEFont8.Image");
            tsbSEFont8.ImageTransparentColor = Color.Magenta;
            tsbSEFont8.Name = "tsbSEFont8";
            tsbSEFont8.Size = new Size(23, 22);
            tsbSEFont8.Text = "8";
            tsbSEFont8.Click += tsbSEFont8_Click;
            // 
            // tsbSEFont12
            // 
            tsbSEFont12.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbSEFont12.Image = (Image)resources.GetObject("tsbSEFont12.Image");
            tsbSEFont12.ImageTransparentColor = Color.Magenta;
            tsbSEFont12.Name = "tsbSEFont12";
            tsbSEFont12.Size = new Size(23, 22);
            tsbSEFont12.Text = "12";
            tsbSEFont12.Click += tsbSEFont12_Click;
            // 
            // tsbSEFont16
            // 
            tsbSEFont16.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbSEFont16.Image = (Image)resources.GetObject("tsbSEFont16.Image");
            tsbSEFont16.ImageTransparentColor = Color.Magenta;
            tsbSEFont16.Name = "tsbSEFont16";
            tsbSEFont16.Size = new Size(23, 22);
            tsbSEFont16.Text = "16";
            tsbSEFont16.Click += tsbSEFont16_Click;
            // 
            // timerScreen
            // 
            timerScreen.Enabled = true;
            timerScreen.Interval = 20;
            timerScreen.Tick += timerScreen_Tick;
            // 
            // frmMain
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 538);
            Controls.Add(toolStripContainer1);
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            Text = "Remcoposer64";
            DragDrop += dockPanel1_DragDrop;
            DragEnter += dockPanel1_DragEnter;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            toolStripContainer1.BottomToolStripPanel.ResumeLayout(false);
            toolStripContainer1.BottomToolStripPanel.PerformLayout();
            toolStripContainer1.ContentPanel.ResumeLayout(false);
            toolStripContainer1.TopToolStripPanel.ResumeLayout(false);
            toolStripContainer1.TopToolStripPanel.PerformLayout();
            toolStripContainer1.ResumeLayout(false);
            toolStripContainer1.PerformLayout();
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            toolStrip3.ResumeLayout(false);
            toolStrip3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem tsmiFile;
        private ToolStripMenuItem tsmiTool;
        private ToolStripMenuItem tsmiHelp;
        private ToolStripMenuItem tsmiNewSequence;
        private ToolStripMenuItem tsmiOpenSequenceFile;
        private ToolStripMenuItem tsmiSaveSequenceFile;
        private ToolStripMenuItem tsmiSaveAs;
        private ToolStripMenuItem tsmiRecentFiles;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem tsmiExit;
        private ToolStripMenuItem tsmiExport;
        private ToolStripMenuItem tsmiImport;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem tsmiOpenLogViewer;
        private ToolStripMenuItem tsmiOpenVstiPalette;
        private ToolStripMenuItem tsmiSetting;
        private ToolStripMenuItem tsmiEdit;
        //private ToolStripMenuItem tsmiPlay_;
        private ToolStripMenuItem tsmiWindow;
        private ToolStripMenuItem tsmiOpenOpePanel;
        private ToolStripMenuItem tsmiOpenInformation;
        private ToolStripMenuItem tsmiTransport;
        private ToolStripMenuItem tsmiPlay;
        private ToolStripMenuItem tsmiStop;
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
        private ToolStripButton tsbMIDIOut_A;
        private ToolStripButton tsbMIDIOut_B;
        private ToolStripButton tsbMIDIOut_C;
        private ToolStripButton tsbMIDIOut_D;
        private ToolStripButton tsbMIDIOut_E;
        private ToolStripButton tsbMIDIOut_F;
        private ToolStripButton tsbMIDIOut_G;
        private StatusStrip statusStrip1;
        private WeifenLuo.WinFormsUI.Docking.DockPanel dockPanel1;
        private WeifenLuo.WinFormsUI.Docking.VS2015DarkTheme vS2015DarkTheme1;
        private WeifenLuo.WinFormsUI.Docking.VisualStudioToolStripExtender visualStudioToolStripExtender1;
        private ToolStripContainer toolStripContainer1;
        private System.Windows.Forms.Timer timerScreen;
        private ToolStrip toolStrip2;
        private ToolStripLabel toolStripLabel2;
        private ToolStripButton tsbTrackRow1;
        private ToolStripButton tsbTrackRow2;
        private ToolStripButton tsbTrackRow3;
        private ToolStrip toolStrip3;
        private ToolStripLabel toolStripLabel3;
        private ToolStripButton tsbSEFont8;
        private ToolStripButton tsbSEFont12;
        private ToolStripButton tsbSEFont16;
        private ToolStripMenuItem tsmiCloseSequenceFile;
        private ToolStripMenuItem testToolStripMenuItem;
        private ToolStripStatusLabel tsmiStatusLabel;
        private ToolStripMenuItem tsmiExportMid0;
        private ToolStripMenuItem tsmiExportMid1;
        private ToolStripMenuItem tsmiExportRcp;
        private ToolStripMenuItem tsmiExportG36;
        private ToolStripMenuItem tsmiAbout;
    }
}
