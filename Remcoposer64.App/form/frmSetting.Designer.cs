//using System.Reflection.Emit;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

//using Remcoposer64.App.Properties;
//using System.Reflection.Emit;

namespace Remcoposer64.App.form
{
    partial class frmSetting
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
            tcSetting = new TabControl();
            tpOutput = new TabPage();
            tbcDeviceCategory = new TabControl();
            tpMIDIOut = new TabPage();
            scMIDIOutSplit = new SplitContainer();
            label16 = new Label();
            dgvMIDIoutPallet = new DataGridView();
            clmID = new DataGridViewTextBoxColumn();
            clmDeviceName = new DataGridViewTextBoxColumn();
            clmManufacturer = new DataGridViewTextBoxColumn();
            clmSpacer = new DataGridViewTextBoxColumn();
            tbcMIDIOutList = new TabControl();
            tpA = new TabPage();
            clmLatencyA = new DataGridViewTextBoxColumn();
            dgvMIDIoutListA = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            clmIsVST = new DataGridViewCheckBoxColumn();
            clmFileName = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            clmAka = new DataGridViewTextBoxColumn();
            clmTypeA = new DataGridViewComboBoxColumn();
            clmBeforeSendA = new DataGridViewComboBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            btnUPMIDIOut_A = new Button();
            btnDownMIDIOut_A = new Button();
            tpB = new TabPage();
            btnUPMIDIOut_B = new Button();
            btnDownMIDIOut_B = new Button();
            clmLatencyB = new DataGridViewTextBoxColumn();
            dgvMIDIoutListB = new DataGridView();
            dataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
            dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
            dataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
            clmAkaB = new DataGridViewTextBoxColumn();
            clmTypeB = new DataGridViewComboBoxColumn();
            clmBeforeSendB = new DataGridViewComboBoxColumn();
            dataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
            tpC = new TabPage();
            btnUPMIDIOut_C = new Button();
            btnDownMIDIOut_C = new Button();
            clmLatencyC = new DataGridViewTextBoxColumn();
            dgvMIDIoutListC = new DataGridView();
            dataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
            dataGridViewCheckBoxColumn3 = new DataGridViewCheckBoxColumn();
            dataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
            clmAkaC = new DataGridViewTextBoxColumn();
            clmTypeC = new DataGridViewComboBoxColumn();
            clmBeforeSendC = new DataGridViewComboBoxColumn();
            dataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn23 = new DataGridViewTextBoxColumn();
            tpD = new TabPage();
            btnUPMIDIOut_D = new Button();
            btnDownMIDIOut_D = new Button();
            clmLatencyD = new DataGridViewTextBoxColumn();
            dgvMIDIoutListD = new DataGridView();
            dataGridViewTextBoxColumn24 = new DataGridViewTextBoxColumn();
            dataGridViewCheckBoxColumn4 = new DataGridViewCheckBoxColumn();
            dataGridViewTextBoxColumn25 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn26 = new DataGridViewTextBoxColumn();
            clmAkaD = new DataGridViewTextBoxColumn();
            clmTypeD = new DataGridViewComboBoxColumn();
            clmBeforeSendD = new DataGridViewComboBoxColumn();
            dataGridViewTextBoxColumn27 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn28 = new DataGridViewTextBoxColumn();
            tpE = new TabPage();
            btnUPMIDIOut_E = new Button();
            btnDownMIDIOut_E = new Button();
            clmLatencyE = new DataGridViewTextBoxColumn();
            dgvMIDIoutListE = new DataGridView();
            dataGridViewTextBoxColumn29 = new DataGridViewTextBoxColumn();
            dataGridViewCheckBoxColumn5 = new DataGridViewCheckBoxColumn();
            dataGridViewTextBoxColumn30 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn31 = new DataGridViewTextBoxColumn();
            clmAkaE = new DataGridViewTextBoxColumn();
            clmTypeE = new DataGridViewComboBoxColumn();
            clmBeforeSendE = new DataGridViewComboBoxColumn();
            dataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
            tpF = new TabPage();
            button9 = new Button();
            btnDownMIDIOut_F = new Button();
            clmLatencyF = new DataGridViewTextBoxColumn();
            dgvMIDIoutListF = new DataGridView();
            dataGridViewTextBoxColumn34 = new DataGridViewTextBoxColumn();
            dataGridViewCheckBoxColumn6 = new DataGridViewCheckBoxColumn();
            dataGridViewTextBoxColumn35 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn36 = new DataGridViewTextBoxColumn();
            clmAkaF = new DataGridViewTextBoxColumn();
            clmTypeF = new DataGridViewComboBoxColumn();
            clmBeforeSendF = new DataGridViewComboBoxColumn();
            dataGridViewTextBoxColumn37 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn38 = new DataGridViewTextBoxColumn();
            tpG = new TabPage();
            btnUPMIDIOut_G = new Button();
            btnDownMIDIOut_G = new Button();
            clmLatencyG = new DataGridViewTextBoxColumn();
            dgvMIDIoutListG = new DataGridView();
            dataGridViewTextBoxColumn39 = new DataGridViewTextBoxColumn();
            dataGridViewCheckBoxColumn7 = new DataGridViewCheckBoxColumn();
            dataGridViewTextBoxColumn40 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn41 = new DataGridViewTextBoxColumn();
            clmAkaG = new DataGridViewTextBoxColumn();
            clmTypeG = new DataGridViewComboBoxColumn();
            clmBeforeSendG = new DataGridViewComboBoxColumn();
            dataGridViewTextBoxColumn42 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn43 = new DataGridViewTextBoxColumn();
            btnAddMIDIout = new Button();
            label18 = new Label();
            btnAddVSTiOut = new Button();
            btnSubMIDIout = new Button();
            tpMIDIIN = new TabPage();
            splitContainer1 = new SplitContainer();
            label1 = new Label();
            dgvMIDIinPallet = new DataGridView();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
            tbcMIDIinList = new TabControl();
            tabPage3 = new TabPage();
            dgvMIDIinListA = new DataGridView();
            dataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
            dataGridViewCheckBoxColumn1 = new DataGridViewCheckBoxColumn();
            dataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
            clmAkaIn = new DataGridViewTextBoxColumn();
            clmTypeInA = new DataGridViewComboBoxColumn();
            dataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
            btnUPMIDIin_A = new Button();
            btnDownMIDIin_A = new Button();
            btnAddVSTiIn = new Button();
            label2 = new Label();
            btnAddMIDIin = new Button();
            btnSubMIDIin = new Button();
            tpAudio = new TabPage();
            audioPanel = new AudioSettingPanel();
            tpPlayer = new TabPage();
            groupBox3 = new GroupBox();
            rbMeasurePlay_Control = new RadioButton();
            rbMeasurePlay_Quick = new RadioButton();
            groupBox1 = new GroupBox();
            rbSlow = new RadioButton();
            rbMiddle = new RadioButton();
            rbFast = new RadioButton();
            cbRCPMuteMode = new CheckBox();
            tpStepEditor = new TabPage();
            cbNotePreview = new CheckBox();
            grpBoxNotePreview = new GroupBox();
            tbNotePreviewVel = new TextBox();
            tbNotePreviewGT = new TextBox();
            tbNotePreviewST = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            tpReset = new TabPage();
            groupBox2 = new GroupBox();
            btnBeforeSend_Default = new Button();
            tbBeforeSend_Custom = new TextBox();
            tbBeforeSend_XGReset = new TextBox();
            label35 = new Label();
            label34 = new Label();
            label32 = new Label();
            tbBeforeSend_GSReset = new TextBox();
            label33 = new Label();
            tbBeforeSend_GMReset = new TextBox();
            label31 = new Label();
            tpShortcutKey = new TabPage();
            cbShortcut2StrokeMode = new CheckBox();
            lblSKKey = new Label();
            btnShortcutImport = new Button();
            btnShortcutExport = new Button();
            btnShortcutAllReset = new Button();
            dgvShortCutKey = new DataGridView();
            clmNumber = new DataGridViewTextBoxColumn();
            clmCategory = new DataGridViewTextBoxColumn();
            clmFunc = new DataGridViewTextBoxColumn();
            clmDisplayName = new DataGridViewTextBoxColumn();
            clmShift = new DataGridViewCheckBoxColumn();
            clmCtrl = new DataGridViewCheckBoxColumn();
            clmAlt = new DataGridViewCheckBoxColumn();
            clmKey = new DataGridViewTextBoxColumn();
            clmShift2 = new DataGridViewCheckBoxColumn();
            clmCtrl2 = new DataGridViewCheckBoxColumn();
            clmAlt2 = new DataGridViewCheckBoxColumn();
            clmKey2 = new DataGridViewTextBoxColumn();
            clmSet = new DataGridViewButtonColumn();
            clmClr = new DataGridViewButtonColumn();
            clmKBDSpacer = new DataGridViewTextBoxColumn();
            btnOK = new Button();
            btnAssociate = new Button();
            tpOther = new TabPage();
            btnCancel = new Button();
            tcSetting.SuspendLayout();
            tpOther.SuspendLayout();
            tpOutput.SuspendLayout();
            tbcDeviceCategory.SuspendLayout();
            tpMIDIOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)scMIDIOutSplit).BeginInit();
            scMIDIOutSplit.Panel1.SuspendLayout();
            scMIDIOutSplit.Panel2.SuspendLayout();
            scMIDIOutSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutPallet).BeginInit();
            tbcMIDIOutList.SuspendLayout();
            tpA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListA).BeginInit();
            tpB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListB).BeginInit();
            tpC.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListC).BeginInit();
            tpD.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListD).BeginInit();
            tpE.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListE).BeginInit();
            tpF.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListF).BeginInit();
            tpG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListG).BeginInit();
            tpMIDIIN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMIDIinPallet).BeginInit();
            tbcMIDIinList.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMIDIinListA).BeginInit();
            tpAudio.SuspendLayout();
            tpPlayer.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox1.SuspendLayout();
            tpStepEditor.SuspendLayout();
            grpBoxNotePreview.SuspendLayout();
            tpReset.SuspendLayout();
            groupBox2.SuspendLayout();
            tpShortcutKey.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShortCutKey).BeginInit();
            SuspendLayout();
            // 
            // tcSetting
            // 
            tcSetting.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tcSetting.Controls.Add(tpOutput);
            tcSetting.Controls.Add(tpAudio);
            tcSetting.Controls.Add(tpPlayer);
            tcSetting.Controls.Add(tpStepEditor);
            tcSetting.Controls.Add(tpReset);
            tcSetting.Controls.Add(tpShortcutKey);
            tcSetting.Controls.Add(tpOther);
            tcSetting.Location = new Point(12, 12);
            tcSetting.Name = "tcSetting";
            tcSetting.SelectedIndex = 0;
            tcSetting.Size = new Size(520, 548);
            tcSetting.TabIndex = 0;
            // 
            // tpOutput
            // 
            tpOutput.Controls.Add(tbcDeviceCategory);
            tpOutput.Location = new Point(4, 24);
            tpOutput.Name = "tpOutput";
            tpOutput.Padding = new Padding(3);
            tpOutput.Size = new Size(512, 520);
            tpOutput.TabIndex = 0;
            tpOutput.Text = "Port";
            tpOutput.UseVisualStyleBackColor = true;
            // 
            // tbcDeviceCategory
            // 
            tbcDeviceCategory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbcDeviceCategory.Controls.Add(tpMIDIOut);
            tbcDeviceCategory.Controls.Add(tpMIDIIN);
            tbcDeviceCategory.Location = new Point(6, 6);
            tbcDeviceCategory.Name = "tbcDeviceCategory";
            tbcDeviceCategory.SelectedIndex = 0;
            tbcDeviceCategory.Size = new Size(500, 508);
            tbcDeviceCategory.TabIndex = 0;
            // 
            // tpMIDIOut
            // 
            tpMIDIOut.Controls.Add(scMIDIOutSplit);
            tpMIDIOut.Location = new Point(4, 24);
            tpMIDIOut.Name = "tpMIDIOut";
            tpMIDIOut.Padding = new Padding(3);
            tpMIDIOut.Size = new Size(492, 480);
            tpMIDIOut.TabIndex = 0;
            tpMIDIOut.Text = "MIDI Out";
            tpMIDIOut.UseVisualStyleBackColor = true;
            // 
            // scMIDIOutSplit
            // 
            scMIDIOutSplit.Dock = DockStyle.Fill;
            scMIDIOutSplit.Location = new Point(3, 3);
            scMIDIOutSplit.Margin = new Padding(4);
            scMIDIOutSplit.Name = "scMIDIOutSplit";
            scMIDIOutSplit.Orientation = Orientation.Horizontal;
            // 
            // scMIDIOutSplit.Panel1
            // 
            scMIDIOutSplit.Panel1.Controls.Add(label16);
            scMIDIOutSplit.Panel1.Controls.Add(dgvMIDIoutPallet);
            // 
            // scMIDIOutSplit.Panel2
            // 
            scMIDIOutSplit.Panel2.Controls.Add(tbcMIDIOutList);
            scMIDIOutSplit.Panel2.Controls.Add(btnAddMIDIout);
            scMIDIOutSplit.Panel2.Controls.Add(label18);
            scMIDIOutSplit.Panel2.Controls.Add(btnAddVSTiOut);
            scMIDIOutSplit.Panel2.Controls.Add(btnSubMIDIout);
            scMIDIOutSplit.Size = new Size(486, 474);
            scMIDIOutSplit.SplitterDistance = 187;
            scMIDIOutSplit.SplitterWidth = 5;
            scMIDIOutSplit.TabIndex = 7;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(4, 0);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(124, 15);
            label16.TabIndex = 0;
            label16.Text = "MIDI Out device pallet";
            // 
            // dgvMIDIoutPallet
            // 
            dgvMIDIoutPallet.AllowUserToAddRows = false;
            dgvMIDIoutPallet.AllowUserToDeleteRows = false;
            dgvMIDIoutPallet.AllowUserToResizeRows = false;
            dgvMIDIoutPallet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMIDIoutPallet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMIDIoutPallet.Columns.AddRange(new DataGridViewColumn[] { clmID, clmDeviceName, clmManufacturer, clmSpacer });
            dgvMIDIoutPallet.Location = new Point(2, 19);
            dgvMIDIoutPallet.Margin = new Padding(4);
            dgvMIDIoutPallet.MultiSelect = false;
            dgvMIDIoutPallet.Name = "dgvMIDIoutPallet";
            dgvMIDIoutPallet.RowHeadersVisible = false;
            dgvMIDIoutPallet.RowTemplate.Height = 21;
            dgvMIDIoutPallet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMIDIoutPallet.Size = new Size(480, 164);
            dgvMIDIoutPallet.TabIndex = 1;
            dgvMIDIoutPallet.CellMouseDoubleClick += dgvMIDIoutPallet_CellMouseDoubleClick;
            // 
            // clmID
            // 
            clmID.Frozen = true;
            clmID.HeaderText = "ID";
            clmID.Name = "clmID";
            clmID.ReadOnly = true;
            clmID.Visible = false;
            clmID.Width = 40;
            // 
            // clmDeviceName
            // 
            clmDeviceName.Frozen = true;
            clmDeviceName.HeaderText = "Device Name";
            clmDeviceName.Name = "clmDeviceName";
            clmDeviceName.ReadOnly = true;
            clmDeviceName.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmDeviceName.Width = 200;
            // 
            // clmManufacturer
            // 
            clmManufacturer.Frozen = true;
            clmManufacturer.HeaderText = "Manufacturer";
            clmManufacturer.Name = "clmManufacturer";
            clmManufacturer.ReadOnly = true;
            clmManufacturer.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // clmSpacer
            // 
            clmSpacer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            clmSpacer.HeaderText = "";
            clmSpacer.Name = "clmSpacer";
            clmSpacer.ReadOnly = true;
            clmSpacer.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tbcMIDIOutList
            // 
            tbcMIDIOutList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbcMIDIOutList.Controls.Add(tpA);
            tbcMIDIOutList.Controls.Add(tpB);
            tbcMIDIOutList.Controls.Add(tpC);
            tbcMIDIOutList.Controls.Add(tpD);
            tbcMIDIOutList.Controls.Add(tpE);
            tbcMIDIOutList.Controls.Add(tpF);
            tbcMIDIOutList.Controls.Add(tpG);
            tbcMIDIOutList.Location = new Point(4, 39);
            tbcMIDIOutList.Margin = new Padding(4);
            tbcMIDIOutList.Name = "tbcMIDIOutList";
            tbcMIDIOutList.SelectedIndex = 0;
            tbcMIDIOutList.Size = new Size(478, 181);
            tbcMIDIOutList.TabIndex = 4;
            // 
            // tpA
            // 
            tpA.Controls.Add(dgvMIDIoutListA);
            tpA.Controls.Add(btnUPMIDIOut_A);
            tpA.Controls.Add(btnDownMIDIOut_A);
            tpA.Location = new Point(4, 24);
            tpA.Margin = new Padding(4);
            tpA.Name = "tpA";
            tpA.Padding = new Padding(4);
            tpA.Size = new Size(470, 153);
            tpA.TabIndex = 0;
            tpA.Tag = "0";
            tpA.Text = "A";
            tpA.UseVisualStyleBackColor = true;
            // 
            // dgvMIDIoutListA
            // 
            dgvMIDIoutListA.AllowUserToAddRows = false;
            dgvMIDIoutListA.AllowUserToDeleteRows = false;
            dgvMIDIoutListA.AllowUserToResizeRows = false;
            dgvMIDIoutListA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMIDIoutListA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMIDIoutListA.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, clmIsVST, clmFileName, dataGridViewTextBoxColumn2, clmAka, clmLatencyA, clmTypeA, clmBeforeSendA, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4 });
            dgvMIDIoutListA.Location = new Point(4, 4);
            dgvMIDIoutListA.Margin = new Padding(4);
            dgvMIDIoutListA.MultiSelect = false;
            dgvMIDIoutListA.Name = "dgvMIDIoutListA";
            dgvMIDIoutListA.RowHeadersVisible = false;
            dgvMIDIoutListA.RowTemplate.Height = 21;
            dgvMIDIoutListA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMIDIoutListA.Size = new Size(428, 145);
            dgvMIDIoutListA.TabIndex = 1;
            dgvMIDIoutListA.CellMouseDoubleClick += dgvMIDIoutListA_CellMouseDoubleClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.Frozen = true;
            dataGridViewTextBoxColumn1.HeaderText = "ID";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            dataGridViewTextBoxColumn1.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn1.Visible = false;
            dataGridViewTextBoxColumn1.Width = 40;
            // 
            // clmIsVST
            // 
            clmIsVST.HeaderText = "IsVST";
            clmIsVST.Name = "clmIsVST";
            clmIsVST.Visible = false;
            // 
            // clmFileName
            // 
            clmFileName.HeaderText = "fileName";
            clmFileName.Name = "clmFileName";
            clmFileName.Resizable = DataGridViewTriState.True;
            clmFileName.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmFileName.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Device Name";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            dataGridViewTextBoxColumn2.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn2.Width = 180;
            // 
            // clmAka
            // 
            clmAka.HeaderText = "Alias";
            clmAka.Name = "clmAka";
            // 
            // clmTypeA
            // 
            clmTypeA.HeaderText = "Type";
            clmTypeA.Items.AddRange(new object[] { "GM" });
            clmTypeA.Name = "clmTypeA";
            clmTypeA.Resizable = DataGridViewTriState.True;
            clmTypeA.Width = 70;
            // 
            // clmBeforeSendA
            // 
            clmBeforeSendA.HeaderText = "Before Send";
            clmBeforeSendA.Items.AddRange(new object[] { "None", "GM Reset", "XG Reset", "GS Reset", "Custom" });
            clmBeforeSendA.Name = "clmBeforeSendA";
            clmBeforeSendA.Resizable = DataGridViewTriState.True;
            clmBeforeSendA.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Manufacturer";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            dataGridViewTextBoxColumn3.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn4.HeaderText = "";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            dataGridViewTextBoxColumn4.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // btnUPMIDIOut_A
            // 
            btnUPMIDIOut_A.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUPMIDIOut_A.Location = new Point(440, 4);
            btnUPMIDIOut_A.Margin = new Padding(4);
            btnUPMIDIOut_A.Name = "btnUPMIDIOut_A";
            btnUPMIDIOut_A.Size = new Size(26, 72);
            btnUPMIDIOut_A.TabIndex = 3;
            btnUPMIDIOut_A.Text = "↑";
            btnUPMIDIOut_A.UseVisualStyleBackColor = true;
            btnUPMIDIOut_A.Click += btnUPMIDIOut_A_Click;
            // 
            // btnDownMIDIOut_A
            // 
            btnDownMIDIOut_A.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDownMIDIOut_A.Location = new Point(440, 77);
            btnDownMIDIOut_A.Margin = new Padding(4);
            btnDownMIDIOut_A.Name = "btnDownMIDIOut_A";
            btnDownMIDIOut_A.Size = new Size(26, 72);
            btnDownMIDIOut_A.TabIndex = 3;
            btnDownMIDIOut_A.Text = "↓";
            btnDownMIDIOut_A.UseVisualStyleBackColor = true;
            btnDownMIDIOut_A.Click += btnDownMIDIOut_A_Click;
            // 
            // tpB
            // 
            tpB.Controls.Add(btnUPMIDIOut_B);
            tpB.Controls.Add(btnDownMIDIOut_B);
            tpB.Controls.Add(dgvMIDIoutListB);
            tpB.Location = new Point(4, 24);
            tpB.Name = "tpB";
            tpB.Size = new Size(470, 153);
            tpB.TabIndex = 1;
            tpB.Text = "B";
            tpB.UseVisualStyleBackColor = true;
            // 
            // btnUPMIDIOut_B
            // 
            btnUPMIDIOut_B.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUPMIDIOut_B.Location = new Point(440, 4);
            btnUPMIDIOut_B.Margin = new Padding(4);
            btnUPMIDIOut_B.Name = "btnUPMIDIOut_B";
            btnUPMIDIOut_B.Size = new Size(26, 72);
            btnUPMIDIOut_B.TabIndex = 4;
            btnUPMIDIOut_B.Text = "↑";
            btnUPMIDIOut_B.UseVisualStyleBackColor = true;
            btnUPMIDIOut_B.Click += btnUPMIDIOut_A_Click;
            // 
            // btnDownMIDIOut_B
            // 
            btnDownMIDIOut_B.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDownMIDIOut_B.Location = new Point(440, 77);
            btnDownMIDIOut_B.Margin = new Padding(4);
            btnDownMIDIOut_B.Name = "btnDownMIDIOut_B";
            btnDownMIDIOut_B.Size = new Size(26, 72);
            btnDownMIDIOut_B.TabIndex = 5;
            btnDownMIDIOut_B.Text = "↓";
            btnDownMIDIOut_B.UseVisualStyleBackColor = true;
            btnDownMIDIOut_B.Click += btnDownMIDIOut_A_Click;
            // 
            // dgvMIDIoutListB
            // 
            dgvMIDIoutListB.AllowUserToAddRows = false;
            dgvMIDIoutListB.AllowUserToDeleteRows = false;
            dgvMIDIoutListB.AllowUserToResizeRows = false;
            dgvMIDIoutListB.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMIDIoutListB.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMIDIoutListB.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn14, dataGridViewCheckBoxColumn2, dataGridViewTextBoxColumn15, dataGridViewTextBoxColumn16, clmAkaB, clmLatencyB, clmTypeB, clmBeforeSendB, dataGridViewTextBoxColumn17, dataGridViewTextBoxColumn18 });
            dgvMIDIoutListB.Location = new Point(4, 4);
            dgvMIDIoutListB.Margin = new Padding(4);
            dgvMIDIoutListB.MultiSelect = false;
            dgvMIDIoutListB.Name = "dgvMIDIoutListB";
            dgvMIDIoutListB.RowHeadersVisible = false;
            dgvMIDIoutListB.RowTemplate.Height = 21;
            dgvMIDIoutListB.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMIDIoutListB.Size = new Size(428, 145);
            dgvMIDIoutListB.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn14
            // 
            dataGridViewTextBoxColumn14.Frozen = true;
            dataGridViewTextBoxColumn14.HeaderText = "ID";
            dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            dataGridViewTextBoxColumn14.ReadOnly = true;
            dataGridViewTextBoxColumn14.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn14.Visible = false;
            dataGridViewTextBoxColumn14.Width = 40;
            // 
            // dataGridViewCheckBoxColumn2
            // 
            dataGridViewCheckBoxColumn2.HeaderText = "IsVST";
            dataGridViewCheckBoxColumn2.Name = "dataGridViewCheckBoxColumn2";
            dataGridViewCheckBoxColumn2.Visible = false;
            // 
            // dataGridViewTextBoxColumn15
            // 
            dataGridViewTextBoxColumn15.HeaderText = "fileName";
            dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            dataGridViewTextBoxColumn15.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn15.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn15.Visible = false;
            // 
            // dataGridViewTextBoxColumn16
            // 
            dataGridViewTextBoxColumn16.HeaderText = "Device Name";
            dataGridViewTextBoxColumn16.Name = "dataGridViewTextBoxColumn16";
            dataGridViewTextBoxColumn16.ReadOnly = true;
            dataGridViewTextBoxColumn16.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn16.Width = 180;
            // 
            // clmAkaB
            // 
            clmAkaB.HeaderText = "Alias";
            clmAkaB.Name = "clmAkaB";
            // 
            // clmTypeB
            // 
            clmTypeB.HeaderText = "Type";
            clmTypeB.Items.AddRange(new object[] { "GM" });
            clmTypeB.Name = "clmTypeB";
            clmTypeB.Resizable = DataGridViewTriState.True;
            clmTypeB.Width = 70;
            // 
            // clmBeforeSendB
            // 
            clmBeforeSendB.HeaderText = "Before Send";
            clmBeforeSendB.Items.AddRange(new object[] { "None", "GM Reset", "XG Reset", "GS Reset", "Custom" });
            clmBeforeSendB.Name = "clmBeforeSendB";
            clmBeforeSendB.Resizable = DataGridViewTriState.True;
            clmBeforeSendB.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewTextBoxColumn17
            // 
            dataGridViewTextBoxColumn17.HeaderText = "Manufacturer";
            dataGridViewTextBoxColumn17.Name = "dataGridViewTextBoxColumn17";
            dataGridViewTextBoxColumn17.ReadOnly = true;
            dataGridViewTextBoxColumn17.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn18
            // 
            dataGridViewTextBoxColumn18.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn18.HeaderText = "";
            dataGridViewTextBoxColumn18.Name = "dataGridViewTextBoxColumn18";
            dataGridViewTextBoxColumn18.ReadOnly = true;
            dataGridViewTextBoxColumn18.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tpC
            // 
            tpC.Controls.Add(btnUPMIDIOut_C);
            tpC.Controls.Add(btnDownMIDIOut_C);
            tpC.Controls.Add(dgvMIDIoutListC);
            tpC.Location = new Point(4, 24);
            tpC.Name = "tpC";
            tpC.Size = new Size(470, 153);
            tpC.TabIndex = 2;
            tpC.Text = "C";
            tpC.UseVisualStyleBackColor = true;
            // 
            // btnUPMIDIOut_C
            // 
            btnUPMIDIOut_C.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUPMIDIOut_C.Location = new Point(440, 4);
            btnUPMIDIOut_C.Margin = new Padding(4);
            btnUPMIDIOut_C.Name = "btnUPMIDIOut_C";
            btnUPMIDIOut_C.Size = new Size(26, 72);
            btnUPMIDIOut_C.TabIndex = 4;
            btnUPMIDIOut_C.Text = "↑";
            btnUPMIDIOut_C.UseVisualStyleBackColor = true;
            btnUPMIDIOut_C.Click += btnUPMIDIOut_A_Click;
            // 
            // btnDownMIDIOut_C
            // 
            btnDownMIDIOut_C.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDownMIDIOut_C.Location = new Point(440, 77);
            btnDownMIDIOut_C.Margin = new Padding(4);
            btnDownMIDIOut_C.Name = "btnDownMIDIOut_C";
            btnDownMIDIOut_C.Size = new Size(26, 72);
            btnDownMIDIOut_C.TabIndex = 5;
            btnDownMIDIOut_C.Text = "↓";
            btnDownMIDIOut_C.UseVisualStyleBackColor = true;
            btnDownMIDIOut_C.Click += btnDownMIDIOut_A_Click;
            // 
            // dgvMIDIoutListC
            // 
            dgvMIDIoutListC.AllowUserToAddRows = false;
            dgvMIDIoutListC.AllowUserToDeleteRows = false;
            dgvMIDIoutListC.AllowUserToResizeRows = false;
            dgvMIDIoutListC.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMIDIoutListC.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMIDIoutListC.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn19, dataGridViewCheckBoxColumn3, dataGridViewTextBoxColumn20, dataGridViewTextBoxColumn21, clmAkaC, clmLatencyC, clmTypeC, clmBeforeSendC, dataGridViewTextBoxColumn22, dataGridViewTextBoxColumn23 });
            dgvMIDIoutListC.Location = new Point(4, 4);
            dgvMIDIoutListC.Margin = new Padding(4);
            dgvMIDIoutListC.MultiSelect = false;
            dgvMIDIoutListC.Name = "dgvMIDIoutListC";
            dgvMIDIoutListC.RowHeadersVisible = false;
            dgvMIDIoutListC.RowTemplate.Height = 21;
            dgvMIDIoutListC.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMIDIoutListC.Size = new Size(428, 145);
            dgvMIDIoutListC.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn19
            // 
            dataGridViewTextBoxColumn19.Frozen = true;
            dataGridViewTextBoxColumn19.HeaderText = "ID";
            dataGridViewTextBoxColumn19.Name = "dataGridViewTextBoxColumn19";
            dataGridViewTextBoxColumn19.ReadOnly = true;
            dataGridViewTextBoxColumn19.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn19.Visible = false;
            dataGridViewTextBoxColumn19.Width = 40;
            // 
            // dataGridViewCheckBoxColumn3
            // 
            dataGridViewCheckBoxColumn3.HeaderText = "IsVST";
            dataGridViewCheckBoxColumn3.Name = "dataGridViewCheckBoxColumn3";
            dataGridViewCheckBoxColumn3.Visible = false;
            // 
            // dataGridViewTextBoxColumn20
            // 
            dataGridViewTextBoxColumn20.HeaderText = "fileName";
            dataGridViewTextBoxColumn20.Name = "dataGridViewTextBoxColumn20";
            dataGridViewTextBoxColumn20.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn20.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn20.Visible = false;
            // 
            // dataGridViewTextBoxColumn21
            // 
            dataGridViewTextBoxColumn21.HeaderText = "Device Name";
            dataGridViewTextBoxColumn21.Name = "dataGridViewTextBoxColumn21";
            dataGridViewTextBoxColumn21.ReadOnly = true;
            dataGridViewTextBoxColumn21.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn21.Width = 180;
            // 
            // clmAkaC
            // 
            clmAkaC.HeaderText = "Alias";
            clmAkaC.Name = "clmAkaC";
            // 
            // clmTypeC
            // 
            clmTypeC.HeaderText = "Type";
            clmTypeC.Items.AddRange(new object[] { "GM" });
            clmTypeC.Name = "clmTypeC";
            clmTypeC.Resizable = DataGridViewTriState.True;
            clmTypeC.Width = 70;
            // 
            // clmBeforeSendC
            // 
            clmBeforeSendC.HeaderText = "Before Send";
            clmBeforeSendC.Items.AddRange(new object[] { "None", "GM Reset", "XG Reset", "GS Reset", "Custom" });
            clmBeforeSendC.Name = "clmBeforeSendC";
            clmBeforeSendC.Resizable = DataGridViewTriState.True;
            clmBeforeSendC.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewTextBoxColumn22
            // 
            dataGridViewTextBoxColumn22.HeaderText = "Manufacturer";
            dataGridViewTextBoxColumn22.Name = "dataGridViewTextBoxColumn22";
            dataGridViewTextBoxColumn22.ReadOnly = true;
            dataGridViewTextBoxColumn22.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn23
            // 
            dataGridViewTextBoxColumn23.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn23.HeaderText = "";
            dataGridViewTextBoxColumn23.Name = "dataGridViewTextBoxColumn23";
            dataGridViewTextBoxColumn23.ReadOnly = true;
            dataGridViewTextBoxColumn23.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tpD
            // 
            tpD.Controls.Add(btnUPMIDIOut_D);
            tpD.Controls.Add(btnDownMIDIOut_D);
            tpD.Controls.Add(dgvMIDIoutListD);
            tpD.Location = new Point(4, 24);
            tpD.Name = "tpD";
            tpD.Size = new Size(470, 153);
            tpD.TabIndex = 3;
            tpD.Text = "D";
            tpD.UseVisualStyleBackColor = true;
            // 
            // btnUPMIDIOut_D
            // 
            btnUPMIDIOut_D.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUPMIDIOut_D.Location = new Point(440, 4);
            btnUPMIDIOut_D.Margin = new Padding(4);
            btnUPMIDIOut_D.Name = "btnUPMIDIOut_D";
            btnUPMIDIOut_D.Size = new Size(26, 72);
            btnUPMIDIOut_D.TabIndex = 4;
            btnUPMIDIOut_D.Text = "↑";
            btnUPMIDIOut_D.UseVisualStyleBackColor = true;
            btnUPMIDIOut_D.Click += btnUPMIDIOut_A_Click;
            // 
            // btnDownMIDIOut_D
            // 
            btnDownMIDIOut_D.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDownMIDIOut_D.Location = new Point(440, 77);
            btnDownMIDIOut_D.Margin = new Padding(4);
            btnDownMIDIOut_D.Name = "btnDownMIDIOut_D";
            btnDownMIDIOut_D.Size = new Size(26, 72);
            btnDownMIDIOut_D.TabIndex = 5;
            btnDownMIDIOut_D.Text = "↓";
            btnDownMIDIOut_D.UseVisualStyleBackColor = true;
            btnDownMIDIOut_D.Click += btnDownMIDIOut_A_Click;
            // 
            // dgvMIDIoutListD
            // 
            dgvMIDIoutListD.AllowUserToAddRows = false;
            dgvMIDIoutListD.AllowUserToDeleteRows = false;
            dgvMIDIoutListD.AllowUserToResizeRows = false;
            dgvMIDIoutListD.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMIDIoutListD.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMIDIoutListD.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn24, dataGridViewCheckBoxColumn4, dataGridViewTextBoxColumn25, dataGridViewTextBoxColumn26, clmAkaD, clmLatencyD, clmTypeD, clmBeforeSendD, dataGridViewTextBoxColumn27, dataGridViewTextBoxColumn28 });
            dgvMIDIoutListD.Location = new Point(4, 4);
            dgvMIDIoutListD.Margin = new Padding(4);
            dgvMIDIoutListD.MultiSelect = false;
            dgvMIDIoutListD.Name = "dgvMIDIoutListD";
            dgvMIDIoutListD.RowHeadersVisible = false;
            dgvMIDIoutListD.RowTemplate.Height = 21;
            dgvMIDIoutListD.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMIDIoutListD.Size = new Size(428, 145);
            dgvMIDIoutListD.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn24
            // 
            dataGridViewTextBoxColumn24.Frozen = true;
            dataGridViewTextBoxColumn24.HeaderText = "ID";
            dataGridViewTextBoxColumn24.Name = "dataGridViewTextBoxColumn24";
            dataGridViewTextBoxColumn24.ReadOnly = true;
            dataGridViewTextBoxColumn24.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn24.Visible = false;
            dataGridViewTextBoxColumn24.Width = 40;
            // 
            // dataGridViewCheckBoxColumn4
            // 
            dataGridViewCheckBoxColumn4.HeaderText = "IsVST";
            dataGridViewCheckBoxColumn4.Name = "dataGridViewCheckBoxColumn4";
            dataGridViewCheckBoxColumn4.Visible = false;
            // 
            // dataGridViewTextBoxColumn25
            // 
            dataGridViewTextBoxColumn25.HeaderText = "fileName";
            dataGridViewTextBoxColumn25.Name = "dataGridViewTextBoxColumn25";
            dataGridViewTextBoxColumn25.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn25.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn25.Visible = false;
            // 
            // dataGridViewTextBoxColumn26
            // 
            dataGridViewTextBoxColumn26.HeaderText = "Device Name";
            dataGridViewTextBoxColumn26.Name = "dataGridViewTextBoxColumn26";
            dataGridViewTextBoxColumn26.ReadOnly = true;
            dataGridViewTextBoxColumn26.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn26.Width = 180;
            // 
            // clmAkaD
            // 
            clmAkaD.HeaderText = "Alias";
            clmAkaD.Name = "clmAkaD";
            // 
            // clmTypeD
            // 
            clmTypeD.HeaderText = "Type";
            clmTypeD.Items.AddRange(new object[] { "GM" });
            clmTypeD.Name = "clmTypeD";
            clmTypeD.Resizable = DataGridViewTriState.True;
            clmTypeD.Width = 70;
            // 
            // clmBeforeSendD
            // 
            clmBeforeSendD.HeaderText = "Before Send";
            clmBeforeSendD.Items.AddRange(new object[] { "None", "GM Reset", "XG Reset", "GS Reset", "Custom" });
            clmBeforeSendD.Name = "clmBeforeSendD";
            clmBeforeSendD.Resizable = DataGridViewTriState.True;
            clmBeforeSendD.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewTextBoxColumn27
            // 
            dataGridViewTextBoxColumn27.HeaderText = "Manufacturer";
            dataGridViewTextBoxColumn27.Name = "dataGridViewTextBoxColumn27";
            dataGridViewTextBoxColumn27.ReadOnly = true;
            dataGridViewTextBoxColumn27.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn28
            // 
            dataGridViewTextBoxColumn28.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn28.HeaderText = "";
            dataGridViewTextBoxColumn28.Name = "dataGridViewTextBoxColumn28";
            dataGridViewTextBoxColumn28.ReadOnly = true;
            dataGridViewTextBoxColumn28.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tpE
            // 
            tpE.Controls.Add(btnUPMIDIOut_E);
            tpE.Controls.Add(btnDownMIDIOut_E);
            tpE.Controls.Add(dgvMIDIoutListE);
            tpE.Location = new Point(4, 24);
            tpE.Name = "tpE";
            tpE.Size = new Size(470, 153);
            tpE.TabIndex = 4;
            tpE.Text = "E";
            tpE.UseVisualStyleBackColor = true;
            // 
            // btnUPMIDIOut_E
            // 
            btnUPMIDIOut_E.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUPMIDIOut_E.Location = new Point(440, 4);
            btnUPMIDIOut_E.Margin = new Padding(4);
            btnUPMIDIOut_E.Name = "btnUPMIDIOut_E";
            btnUPMIDIOut_E.Size = new Size(26, 72);
            btnUPMIDIOut_E.TabIndex = 4;
            btnUPMIDIOut_E.Text = "↑";
            btnUPMIDIOut_E.UseVisualStyleBackColor = true;
            btnUPMIDIOut_E.Click += btnUPMIDIOut_A_Click;
            // 
            // btnDownMIDIOut_E
            // 
            btnDownMIDIOut_E.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDownMIDIOut_E.Location = new Point(440, 77);
            btnDownMIDIOut_E.Margin = new Padding(4);
            btnDownMIDIOut_E.Name = "btnDownMIDIOut_E";
            btnDownMIDIOut_E.Size = new Size(26, 72);
            btnDownMIDIOut_E.TabIndex = 5;
            btnDownMIDIOut_E.Text = "↓";
            btnDownMIDIOut_E.UseVisualStyleBackColor = true;
            btnDownMIDIOut_E.Click += btnDownMIDIOut_A_Click;
            // 
            // dgvMIDIoutListE
            // 
            dgvMIDIoutListE.AllowUserToAddRows = false;
            dgvMIDIoutListE.AllowUserToDeleteRows = false;
            dgvMIDIoutListE.AllowUserToResizeRows = false;
            dgvMIDIoutListE.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMIDIoutListE.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMIDIoutListE.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn29, dataGridViewCheckBoxColumn5, dataGridViewTextBoxColumn30, dataGridViewTextBoxColumn31, clmAkaE, clmLatencyE, clmTypeE, clmBeforeSendE, dataGridViewTextBoxColumn32, dataGridViewTextBoxColumn33 });
            dgvMIDIoutListE.Location = new Point(4, 4);
            dgvMIDIoutListE.Margin = new Padding(4);
            dgvMIDIoutListE.MultiSelect = false;
            dgvMIDIoutListE.Name = "dgvMIDIoutListE";
            dgvMIDIoutListE.RowHeadersVisible = false;
            dgvMIDIoutListE.RowTemplate.Height = 21;
            dgvMIDIoutListE.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMIDIoutListE.Size = new Size(428, 145);
            dgvMIDIoutListE.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn29
            // 
            dataGridViewTextBoxColumn29.Frozen = true;
            dataGridViewTextBoxColumn29.HeaderText = "ID";
            dataGridViewTextBoxColumn29.Name = "dataGridViewTextBoxColumn29";
            dataGridViewTextBoxColumn29.ReadOnly = true;
            dataGridViewTextBoxColumn29.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn29.Visible = false;
            dataGridViewTextBoxColumn29.Width = 40;
            // 
            // dataGridViewCheckBoxColumn5
            // 
            dataGridViewCheckBoxColumn5.HeaderText = "IsVST";
            dataGridViewCheckBoxColumn5.Name = "dataGridViewCheckBoxColumn5";
            dataGridViewCheckBoxColumn5.Visible = false;
            // 
            // dataGridViewTextBoxColumn30
            // 
            dataGridViewTextBoxColumn30.HeaderText = "fileName";
            dataGridViewTextBoxColumn30.Name = "dataGridViewTextBoxColumn30";
            dataGridViewTextBoxColumn30.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn30.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn30.Visible = false;
            // 
            // dataGridViewTextBoxColumn31
            // 
            dataGridViewTextBoxColumn31.HeaderText = "Device Name";
            dataGridViewTextBoxColumn31.Name = "dataGridViewTextBoxColumn31";
            dataGridViewTextBoxColumn31.ReadOnly = true;
            dataGridViewTextBoxColumn31.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn31.Width = 180;
            // 
            // clmAkaE
            // 
            clmAkaE.HeaderText = "Alias";
            clmAkaE.Name = "clmAkaE";
            // 
            // clmTypeE
            // 
            clmTypeE.HeaderText = "Type";
            clmTypeE.Items.AddRange(new object[] { "GM" });
            clmTypeE.Name = "clmTypeE";
            clmTypeE.Resizable = DataGridViewTriState.True;
            clmTypeE.Width = 70;
            // 
            // clmBeforeSendE
            // 
            clmBeforeSendE.HeaderText = "Before Send";
            clmBeforeSendE.Items.AddRange(new object[] { "None", "GM Reset", "XG Reset", "GS Reset", "Custom" });
            clmBeforeSendE.Name = "clmBeforeSendE";
            clmBeforeSendE.Resizable = DataGridViewTriState.True;
            clmBeforeSendE.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewTextBoxColumn32
            // 
            dataGridViewTextBoxColumn32.HeaderText = "Manufacturer";
            dataGridViewTextBoxColumn32.Name = "dataGridViewTextBoxColumn32";
            dataGridViewTextBoxColumn32.ReadOnly = true;
            dataGridViewTextBoxColumn32.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn33
            // 
            dataGridViewTextBoxColumn33.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn33.HeaderText = "";
            dataGridViewTextBoxColumn33.Name = "dataGridViewTextBoxColumn33";
            dataGridViewTextBoxColumn33.ReadOnly = true;
            dataGridViewTextBoxColumn33.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tpF
            // 
            tpF.Controls.Add(button9);
            tpF.Controls.Add(btnDownMIDIOut_F);
            tpF.Controls.Add(dgvMIDIoutListF);
            tpF.Location = new Point(4, 24);
            tpF.Name = "tpF";
            tpF.Size = new Size(470, 153);
            tpF.TabIndex = 5;
            tpF.Text = "F";
            tpF.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            button9.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button9.Location = new Point(440, 4);
            button9.Margin = new Padding(4);
            button9.Name = "button9";
            button9.Size = new Size(26, 72);
            button9.TabIndex = 4;
            button9.Text = "↑";
            button9.UseVisualStyleBackColor = true;
            button9.Click += btnUPMIDIOut_A_Click;
            // 
            // btnDownMIDIOut_F
            // 
            btnDownMIDIOut_F.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDownMIDIOut_F.Location = new Point(440, 77);
            btnDownMIDIOut_F.Margin = new Padding(4);
            btnDownMIDIOut_F.Name = "btnDownMIDIOut_F";
            btnDownMIDIOut_F.Size = new Size(26, 72);
            btnDownMIDIOut_F.TabIndex = 5;
            btnDownMIDIOut_F.Text = "↓";
            btnDownMIDIOut_F.UseVisualStyleBackColor = true;
            btnDownMIDIOut_F.Click += btnDownMIDIOut_A_Click;
            // 
            // dgvMIDIoutListF
            // 
            dgvMIDIoutListF.AllowUserToAddRows = false;
            dgvMIDIoutListF.AllowUserToDeleteRows = false;
            dgvMIDIoutListF.AllowUserToResizeRows = false;
            dgvMIDIoutListF.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMIDIoutListF.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMIDIoutListF.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn34, dataGridViewCheckBoxColumn6, dataGridViewTextBoxColumn35, dataGridViewTextBoxColumn36, clmAkaF, clmLatencyF, clmTypeF, clmBeforeSendF, dataGridViewTextBoxColumn37, dataGridViewTextBoxColumn38 });
            dgvMIDIoutListF.Location = new Point(4, 4);
            dgvMIDIoutListF.Margin = new Padding(4);
            dgvMIDIoutListF.MultiSelect = false;
            dgvMIDIoutListF.Name = "dgvMIDIoutListF";
            dgvMIDIoutListF.RowHeadersVisible = false;
            dgvMIDIoutListF.RowTemplate.Height = 21;
            dgvMIDIoutListF.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMIDIoutListF.Size = new Size(428, 145);
            dgvMIDIoutListF.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn34
            // 
            dataGridViewTextBoxColumn34.Frozen = true;
            dataGridViewTextBoxColumn34.HeaderText = "ID";
            dataGridViewTextBoxColumn34.Name = "dataGridViewTextBoxColumn34";
            dataGridViewTextBoxColumn34.ReadOnly = true;
            dataGridViewTextBoxColumn34.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn34.Visible = false;
            dataGridViewTextBoxColumn34.Width = 40;
            // 
            // dataGridViewCheckBoxColumn6
            // 
            dataGridViewCheckBoxColumn6.HeaderText = "IsVST";
            dataGridViewCheckBoxColumn6.Name = "dataGridViewCheckBoxColumn6";
            dataGridViewCheckBoxColumn6.Visible = false;
            // 
            // dataGridViewTextBoxColumn35
            // 
            dataGridViewTextBoxColumn35.HeaderText = "fileName";
            dataGridViewTextBoxColumn35.Name = "dataGridViewTextBoxColumn35";
            dataGridViewTextBoxColumn35.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn35.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn35.Visible = false;
            // 
            // dataGridViewTextBoxColumn36
            // 
            dataGridViewTextBoxColumn36.HeaderText = "Device Name";
            dataGridViewTextBoxColumn36.Name = "dataGridViewTextBoxColumn36";
            dataGridViewTextBoxColumn36.ReadOnly = true;
            dataGridViewTextBoxColumn36.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn36.Width = 180;
            // 
            // clmAkaF
            // 
            clmAkaF.HeaderText = "Alias";
            clmAkaF.Name = "clmAkaF";
            // 
            // clmTypeF
            // 
            clmTypeF.HeaderText = "Type";
            clmTypeF.Items.AddRange(new object[] { "GM" });
            clmTypeF.Name = "clmTypeF";
            clmTypeF.Resizable = DataGridViewTriState.True;
            clmTypeF.Width = 70;
            // 
            // clmBeforeSendF
            // 
            clmBeforeSendF.HeaderText = "Before Send";
            clmBeforeSendF.Items.AddRange(new object[] { "None", "GM Reset", "XG Reset", "GS Reset", "Custom" });
            clmBeforeSendF.Name = "clmBeforeSendF";
            clmBeforeSendF.Resizable = DataGridViewTriState.True;
            clmBeforeSendF.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewTextBoxColumn37
            // 
            dataGridViewTextBoxColumn37.HeaderText = "Manufacturer";
            dataGridViewTextBoxColumn37.Name = "dataGridViewTextBoxColumn37";
            dataGridViewTextBoxColumn37.ReadOnly = true;
            dataGridViewTextBoxColumn37.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn38
            // 
            dataGridViewTextBoxColumn38.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn38.HeaderText = "";
            dataGridViewTextBoxColumn38.Name = "dataGridViewTextBoxColumn38";
            dataGridViewTextBoxColumn38.ReadOnly = true;
            dataGridViewTextBoxColumn38.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tpG
            // 
            tpG.Controls.Add(btnUPMIDIOut_G);
            tpG.Controls.Add(btnDownMIDIOut_G);
            tpG.Controls.Add(dgvMIDIoutListG);
            tpG.Location = new Point(4, 24);
            tpG.Name = "tpG";
            tpG.Size = new Size(470, 153);
            tpG.TabIndex = 6;
            tpG.Text = "G";
            tpG.UseVisualStyleBackColor = true;
            // 
            // btnUPMIDIOut_G
            // 
            btnUPMIDIOut_G.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUPMIDIOut_G.Location = new Point(440, 4);
            btnUPMIDIOut_G.Margin = new Padding(4);
            btnUPMIDIOut_G.Name = "btnUPMIDIOut_G";
            btnUPMIDIOut_G.Size = new Size(26, 72);
            btnUPMIDIOut_G.TabIndex = 4;
            btnUPMIDIOut_G.Text = "↑";
            btnUPMIDIOut_G.UseVisualStyleBackColor = true;
            btnUPMIDIOut_G.Click += btnUPMIDIOut_A_Click;
            // 
            // btnDownMIDIOut_G
            // 
            btnDownMIDIOut_G.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDownMIDIOut_G.Location = new Point(440, 77);
            btnDownMIDIOut_G.Margin = new Padding(4);
            btnDownMIDIOut_G.Name = "btnDownMIDIOut_G";
            btnDownMIDIOut_G.Size = new Size(26, 72);
            btnDownMIDIOut_G.TabIndex = 5;
            btnDownMIDIOut_G.Text = "↓";
            btnDownMIDIOut_G.UseVisualStyleBackColor = true;
            btnDownMIDIOut_G.Click += btnDownMIDIOut_A_Click;
            // 
            // dgvMIDIoutListG
            // 
            dgvMIDIoutListG.AllowUserToAddRows = false;
            dgvMIDIoutListG.AllowUserToDeleteRows = false;
            dgvMIDIoutListG.AllowUserToResizeRows = false;
            dgvMIDIoutListG.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMIDIoutListG.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMIDIoutListG.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn39, dataGridViewCheckBoxColumn7, dataGridViewTextBoxColumn40, dataGridViewTextBoxColumn41, clmAkaG, clmLatencyG, clmTypeG, clmBeforeSendG, dataGridViewTextBoxColumn42, dataGridViewTextBoxColumn43 });
            dgvMIDIoutListG.Location = new Point(4, 4);
            dgvMIDIoutListG.Margin = new Padding(4);
            dgvMIDIoutListG.MultiSelect = false;
            dgvMIDIoutListG.Name = "dgvMIDIoutListG";
            dgvMIDIoutListG.RowHeadersVisible = false;
            dgvMIDIoutListG.RowTemplate.Height = 21;
            dgvMIDIoutListG.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMIDIoutListG.Size = new Size(428, 145);
            dgvMIDIoutListG.TabIndex = 2;
            // 
            // dataGridViewTextBoxColumn39
            // 
            dataGridViewTextBoxColumn39.Frozen = true;
            dataGridViewTextBoxColumn39.HeaderText = "ID";
            dataGridViewTextBoxColumn39.Name = "dataGridViewTextBoxColumn39";
            dataGridViewTextBoxColumn39.ReadOnly = true;
            dataGridViewTextBoxColumn39.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn39.Visible = false;
            dataGridViewTextBoxColumn39.Width = 40;
            // 
            // dataGridViewCheckBoxColumn7
            // 
            dataGridViewCheckBoxColumn7.HeaderText = "IsVST";
            dataGridViewCheckBoxColumn7.Name = "dataGridViewCheckBoxColumn7";
            dataGridViewCheckBoxColumn7.Visible = false;
            // 
            // dataGridViewTextBoxColumn40
            // 
            dataGridViewTextBoxColumn40.HeaderText = "fileName";
            dataGridViewTextBoxColumn40.Name = "dataGridViewTextBoxColumn40";
            dataGridViewTextBoxColumn40.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn40.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn40.Visible = false;
            // 
            // dataGridViewTextBoxColumn41
            // 
            dataGridViewTextBoxColumn41.HeaderText = "Device Name";
            dataGridViewTextBoxColumn41.Name = "dataGridViewTextBoxColumn41";
            dataGridViewTextBoxColumn41.ReadOnly = true;
            dataGridViewTextBoxColumn41.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn41.Width = 180;
            // 
            // clmAkaG
            // 
            clmAkaG.HeaderText = "Alias";
            clmAkaG.Name = "clmAkaG";
            // 
            // clmTypeG
            // 
            clmTypeG.HeaderText = "Type";
            clmTypeG.Items.AddRange(new object[] { "GM" });
            clmTypeG.Name = "clmTypeG";
            clmTypeG.Resizable = DataGridViewTriState.True;
            clmTypeG.Width = 70;
            // 
            // clmBeforeSendG
            // 
            clmBeforeSendG.HeaderText = "Before Send";
            clmBeforeSendG.Items.AddRange(new object[] { "None", "GM Reset", "XG Reset", "GS Reset", "Custom" });
            clmBeforeSendG.Name = "clmBeforeSendG";
            clmBeforeSendG.Resizable = DataGridViewTriState.True;
            clmBeforeSendG.SortMode = DataGridViewColumnSortMode.Automatic;
            // 
            // dataGridViewTextBoxColumn42
            // 
            dataGridViewTextBoxColumn42.HeaderText = "Manufacturer";
            dataGridViewTextBoxColumn42.Name = "dataGridViewTextBoxColumn42";
            dataGridViewTextBoxColumn42.ReadOnly = true;
            dataGridViewTextBoxColumn42.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn43
            // 
            dataGridViewTextBoxColumn43.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn43.HeaderText = "";
            dataGridViewTextBoxColumn43.Name = "dataGridViewTextBoxColumn43";
            dataGridViewTextBoxColumn43.ReadOnly = true;
            dataGridViewTextBoxColumn43.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // btnAddMIDIout
            // 
            btnAddMIDIout.Location = new Point(138, 5);
            btnAddMIDIout.Margin = new Padding(4);
            btnAddMIDIout.Name = "btnAddMIDIout";
            btnAddMIDIout.Size = new Size(76, 30);
            btnAddMIDIout.TabIndex = 3;
            btnAddMIDIout.Text = "↓ +";
            btnAddMIDIout.UseVisualStyleBackColor = true;
            btnAddMIDIout.Click += btnAddMIDIout_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(7, 20);
            label18.Margin = new Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new Size(73, 15);
            label18.TabIndex = 2;
            label18.Text = "MIDI Out list";
            // 
            // btnAddVSTiOut
            // 
            btnAddVSTiOut.Enabled = false;
            btnAddVSTiOut.Location = new Point(307, 5);
            btnAddVSTiOut.Margin = new Padding(4);
            btnAddVSTiOut.Name = "btnAddVSTiOut";
            btnAddVSTiOut.Size = new Size(76, 29);
            btnAddVSTiOut.TabIndex = 5;
            btnAddVSTiOut.Text = "Add VSTi";
            btnAddVSTiOut.UseVisualStyleBackColor = true;
            btnAddVSTiOut.Visible = false;
            // 
            // btnSubMIDIout
            // 
            btnSubMIDIout.Location = new Point(222, 5);
            btnSubMIDIout.Margin = new Padding(4);
            btnSubMIDIout.Name = "btnSubMIDIout";
            btnSubMIDIout.Size = new Size(77, 30);
            btnSubMIDIout.TabIndex = 3;
            btnSubMIDIout.Text = "-";
            btnSubMIDIout.UseVisualStyleBackColor = true;
            btnSubMIDIout.Click += btnSubMIDIout_Click;
            // 
            // tpMIDIIN
            // 
            tpMIDIIN.Controls.Add(splitContainer1);
            tpMIDIIN.Location = new Point(4, 24);
            tpMIDIIN.Name = "tpMIDIIN";
            tpMIDIIN.Padding = new Padding(3);
            tpMIDIIN.Size = new Size(492, 480);
            tpMIDIIN.TabIndex = 1;
            tpMIDIIN.Text = "MIDI In";
            tpMIDIIN.UseVisualStyleBackColor = true;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(3, 3);
            splitContainer1.Margin = new Padding(4);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(dgvMIDIinPallet);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(tbcMIDIinList);
            splitContainer1.Panel2.Controls.Add(btnAddVSTiIn);
            splitContainer1.Panel2.Controls.Add(label2);
            splitContainer1.Panel2.Controls.Add(btnAddMIDIin);
            splitContainer1.Panel2.Controls.Add(btnSubMIDIin);
            splitContainer1.Size = new Size(486, 474);
            splitContainer1.SplitterDistance = 187;
            splitContainer1.SplitterWidth = 5;
            splitContainer1.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 0);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(114, 15);
            label1.TabIndex = 0;
            label1.Text = "MIDI In device pallet";
            // 
            // dgvMIDIinPallet
            // 
            dgvMIDIinPallet.AllowUserToAddRows = false;
            dgvMIDIinPallet.AllowUserToDeleteRows = false;
            dgvMIDIinPallet.AllowUserToResizeRows = false;
            dgvMIDIinPallet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMIDIinPallet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMIDIinPallet.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7, dataGridViewTextBoxColumn8 });
            dgvMIDIinPallet.Location = new Point(2, 19);
            dgvMIDIinPallet.Margin = new Padding(4);
            dgvMIDIinPallet.MultiSelect = false;
            dgvMIDIinPallet.Name = "dgvMIDIinPallet";
            dgvMIDIinPallet.RowHeadersVisible = false;
            dgvMIDIinPallet.RowTemplate.Height = 21;
            dgvMIDIinPallet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMIDIinPallet.Size = new Size(480, 164);
            dgvMIDIinPallet.TabIndex = 1;
            dgvMIDIinPallet.CellMouseDoubleClick += dgvMIDIinPallet_CellMouseDoubleClick;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.Frozen = true;
            dataGridViewTextBoxColumn5.HeaderText = "ID";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            dataGridViewTextBoxColumn5.Visible = false;
            dataGridViewTextBoxColumn5.Width = 40;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.Frozen = true;
            dataGridViewTextBoxColumn6.HeaderText = "Device Name";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            dataGridViewTextBoxColumn6.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn6.Width = 200;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.Frozen = true;
            dataGridViewTextBoxColumn7.HeaderText = "Manufacturer";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            dataGridViewTextBoxColumn7.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn8
            // 
            dataGridViewTextBoxColumn8.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn8.HeaderText = "";
            dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            dataGridViewTextBoxColumn8.ReadOnly = true;
            dataGridViewTextBoxColumn8.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // tbcMIDIinList
            // 
            tbcMIDIinList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tbcMIDIinList.Controls.Add(tabPage3);
            tbcMIDIinList.Location = new Point(4, 39);
            tbcMIDIinList.Margin = new Padding(4);
            tbcMIDIinList.Name = "tbcMIDIinList";
            tbcMIDIinList.SelectedIndex = 0;
            tbcMIDIinList.Size = new Size(478, 181);
            tbcMIDIinList.TabIndex = 4;
            // 
            // tabPage3
            // 
            tabPage3.Controls.Add(dgvMIDIinListA);
            tabPage3.Controls.Add(btnUPMIDIin_A);
            tabPage3.Controls.Add(btnDownMIDIin_A);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Margin = new Padding(4);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(4);
            tabPage3.Size = new Size(470, 153);
            tabPage3.TabIndex = 0;
            tabPage3.Tag = "0";
            tabPage3.Text = "...";
            tabPage3.UseVisualStyleBackColor = true;
            // 
            // dgvMIDIinListA
            // 
            dgvMIDIinListA.AllowUserToAddRows = false;
            dgvMIDIinListA.AllowUserToDeleteRows = false;
            dgvMIDIinListA.AllowUserToResizeRows = false;
            dgvMIDIinListA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMIDIinListA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMIDIinListA.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn9, dataGridViewCheckBoxColumn1, dataGridViewTextBoxColumn10, dataGridViewTextBoxColumn11, clmAkaIn, clmTypeInA, dataGridViewTextBoxColumn12, dataGridViewTextBoxColumn13 });
            dgvMIDIinListA.Location = new Point(4, 4);
            dgvMIDIinListA.Margin = new Padding(4);
            dgvMIDIinListA.MultiSelect = false;
            dgvMIDIinListA.Name = "dgvMIDIinListA";
            dgvMIDIinListA.RowHeadersVisible = false;
            dgvMIDIinListA.RowTemplate.Height = 21;
            dgvMIDIinListA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMIDIinListA.Size = new Size(428, 145);
            dgvMIDIinListA.TabIndex = 1;
            dgvMIDIinListA.CellMouseDoubleClick += dgvMIDIinListA_CellMouseDoubleClick;
            // 
            // dataGridViewTextBoxColumn9
            // 
            dataGridViewTextBoxColumn9.Frozen = true;
            dataGridViewTextBoxColumn9.HeaderText = "ID";
            dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            dataGridViewTextBoxColumn9.ReadOnly = true;
            dataGridViewTextBoxColumn9.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn9.Visible = false;
            dataGridViewTextBoxColumn9.Width = 40;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            dataGridViewCheckBoxColumn1.HeaderText = "IsVST";
            dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            dataGridViewCheckBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn10
            // 
            dataGridViewTextBoxColumn10.HeaderText = "fileName";
            dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            dataGridViewTextBoxColumn10.Resizable = DataGridViewTriState.True;
            dataGridViewTextBoxColumn10.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn10.Visible = false;
            // 
            // dataGridViewTextBoxColumn11
            // 
            dataGridViewTextBoxColumn11.HeaderText = "Device Name";
            dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            dataGridViewTextBoxColumn11.ReadOnly = true;
            dataGridViewTextBoxColumn11.SortMode = DataGridViewColumnSortMode.NotSortable;
            dataGridViewTextBoxColumn11.Width = 180;
            // 
            // clmAkaIn
            // 
            clmAkaIn.HeaderText = "Alias";
            clmAkaIn.Name = "clmAkaIn";
            // 
            // clmTypeInA
            // 
            clmTypeInA.HeaderText = "Type";
            clmTypeInA.Items.AddRange(new object[] { "GM" });
            clmTypeInA.Name = "clmTypeInA";
            clmTypeInA.Resizable = DataGridViewTriState.True;
            clmTypeInA.Width = 70;
            // 
            // dataGridViewTextBoxColumn12
            // 
            dataGridViewTextBoxColumn12.HeaderText = "Manufacturer";
            dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            dataGridViewTextBoxColumn12.ReadOnly = true;
            dataGridViewTextBoxColumn12.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // dataGridViewTextBoxColumn13
            // 
            dataGridViewTextBoxColumn13.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewTextBoxColumn13.HeaderText = "";
            dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            dataGridViewTextBoxColumn13.ReadOnly = true;
            dataGridViewTextBoxColumn13.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // btnUPMIDIin_A
            // 
            btnUPMIDIin_A.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnUPMIDIin_A.Location = new Point(440, 4);
            btnUPMIDIin_A.Margin = new Padding(4);
            btnUPMIDIin_A.Name = "btnUPMIDIin_A";
            btnUPMIDIin_A.Size = new Size(26, 72);
            btnUPMIDIin_A.TabIndex = 3;
            btnUPMIDIin_A.Text = "↑";
            btnUPMIDIin_A.UseVisualStyleBackColor = true;
            btnUPMIDIin_A.Click += btnUPMIDIin_A_Click;
            // 
            // btnDownMIDIin_A
            // 
            btnDownMIDIin_A.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDownMIDIin_A.Location = new Point(440, 77);
            btnDownMIDIin_A.Margin = new Padding(4);
            btnDownMIDIin_A.Name = "btnDownMIDIin_A";
            btnDownMIDIin_A.Size = new Size(26, 72);
            btnDownMIDIin_A.TabIndex = 3;
            btnDownMIDIin_A.Text = "↓";
            btnDownMIDIin_A.UseVisualStyleBackColor = true;
            btnDownMIDIin_A.Click += btnDownMIDIin_A_Click;
            // 
            // btnAddVSTiIn
            // 
            btnAddVSTiIn.Enabled = false;
            btnAddVSTiIn.Location = new Point(307, 5);
            btnAddVSTiIn.Margin = new Padding(4);
            btnAddVSTiIn.Name = "btnAddVSTiIn";
            btnAddVSTiIn.Size = new Size(76, 29);
            btnAddVSTiIn.TabIndex = 5;
            btnAddVSTiIn.Text = "Add VSTi";
            btnAddVSTiIn.UseVisualStyleBackColor = true;
            btnAddVSTiIn.Visible = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 20);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(63, 15);
            label2.TabIndex = 2;
            label2.Text = "MIDI In list";
            // 
            // btnAddMIDIin
            // 
            btnAddMIDIin.Location = new Point(138, 5);
            btnAddMIDIin.Margin = new Padding(4);
            btnAddMIDIin.Name = "btnAddMIDIin";
            btnAddMIDIin.Size = new Size(76, 30);
            btnAddMIDIin.TabIndex = 3;
            btnAddMIDIin.Text = "↓ +";
            btnAddMIDIin.UseVisualStyleBackColor = true;
            btnAddMIDIin.Click += btnAddMIDIin_Click;
            // 
            // btnSubMIDIin
            // 
            btnSubMIDIin.Location = new Point(222, 5);
            btnSubMIDIin.Margin = new Padding(4);
            btnSubMIDIin.Name = "btnSubMIDIin";
            btnSubMIDIin.Size = new Size(77, 30);
            btnSubMIDIin.TabIndex = 3;
            btnSubMIDIin.Text = "-";
            btnSubMIDIin.UseVisualStyleBackColor = true;
            btnSubMIDIin.Click += btnSubMIDIin_Click;
            // 
            // tpAudio
            // 
            tpAudio.Controls.Add(audioPanel);
            tpAudio.Location = new Point(4, 24);
            tpAudio.Name = "tpAudio";
            tpAudio.Padding = new Padding(3);
            tpAudio.Size = new Size(512, 520);
            tpAudio.TabIndex = 5;
            tpAudio.Text = "Audio";
            tpAudio.UseVisualStyleBackColor = true;
            // 
            // audioPanel
            // 
            audioPanel.Dock = DockStyle.Fill;
            audioPanel.Location = new Point(3, 3);
            audioPanel.Name = "audioPanel";
            audioPanel.Size = new Size(506, 514);
            audioPanel.TabIndex = 0;
            // 
            // tpPlayer
            // 
            tpPlayer.Controls.Add(groupBox3);
            tpPlayer.Controls.Add(groupBox1);
            tpPlayer.Controls.Add(cbRCPMuteMode);
            tpPlayer.Location = new Point(4, 24);
            tpPlayer.Name = "tpPlayer";
            tpPlayer.Size = new Size(192, 72);
            tpPlayer.TabIndex = 1;
            tpPlayer.Text = "Player";
            tpPlayer.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(rbMeasurePlay_Control);
            groupBox3.Controls.Add(rbMeasurePlay_Quick);
            groupBox3.Location = new Point(4, 158);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(200, 85);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "MeasurePlay Mode";
            // 
            // rbMeasurePlay_Control
            // 
            rbMeasurePlay_Control.AutoSize = true;
            rbMeasurePlay_Control.Location = new Point(6, 47);
            rbMeasurePlay_Control.Name = "rbMeasurePlay_Control";
            rbMeasurePlay_Control.Size = new Size(142, 19);
            rbMeasurePlay_Control.TabIndex = 0;
            rbMeasurePlay_Control.TabStop = true;
            rbMeasurePlay_Control.Text = "Control enabled(Slow)";
            rbMeasurePlay_Control.UseVisualStyleBackColor = true;
            // 
            // rbMeasurePlay_Quick
            // 
            rbMeasurePlay_Quick.AutoSize = true;
            rbMeasurePlay_Quick.Location = new Point(6, 22);
            rbMeasurePlay_Quick.Name = "rbMeasurePlay_Quick";
            rbMeasurePlay_Quick.Size = new Size(56, 19);
            rbMeasurePlay_Quick.TabIndex = 0;
            rbMeasurePlay_Quick.TabStop = true;
            rbMeasurePlay_Quick.Text = "Quick";
            rbMeasurePlay_Quick.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbSlow);
            groupBox1.Controls.Add(rbMiddle);
            groupBox1.Controls.Add(rbFast);
            groupBox1.Location = new Point(3, 48);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(496, 104);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Skip mode Type";
            // 
            // rbSlow
            // 
            rbSlow.AutoSize = true;
            rbSlow.Location = new Point(6, 72);
            rbSlow.Name = "rbSlow";
            rbSlow.Size = new Size(283, 19);
            rbSlow.TabIndex = 2;
            rbSlow.TabStop = true;
            rbSlow.Text = "Slow(Send controls incrementally while skipping)";
            rbSlow.UseVisualStyleBackColor = true;
            // 
            // rbMiddle
            // 
            rbMiddle.AutoSize = true;
            rbMiddle.Location = new Point(6, 47);
            rbMiddle.Name = "rbMiddle";
            rbMiddle.Size = new Size(225, 19);
            rbMiddle.TabIndex = 1;
            rbMiddle.TabStop = true;
            rbMiddle.Text = "Middle(Send Controls While Skipping)";
            rbMiddle.UseVisualStyleBackColor = true;
            // 
            // rbFast
            // 
            rbFast.AutoSize = true;
            rbFast.Location = new Point(6, 22);
            rbFast.Name = "rbFast";
            rbFast.Size = new Size(310, 19);
            rbFast.TabIndex = 0;
            rbFast.TabStop = true;
            rbFast.Text = "Fast (Send controls in bulk when skipping is complete)";
            rbFast.UseVisualStyleBackColor = true;
            // 
            // cbRCPMuteMode
            // 
            cbRCPMuteMode.AutoSize = true;
            cbRCPMuteMode.Location = new Point(26, 23);
            cbRCPMuteMode.Name = "cbRCPMuteMode";
            cbRCPMuteMode.Size = new Size(203, 19);
            cbRCPMuteMode.TabIndex = 0;
            cbRCPMuteMode.Text = "RCP-compatible-style mute mode";
            cbRCPMuteMode.UseVisualStyleBackColor = true;
            // 
            // tpStepEditor
            // 
            tpStepEditor.Controls.Add(cbNotePreview);
            tpStepEditor.Controls.Add(grpBoxNotePreview);
            tpStepEditor.Location = new Point(4, 24);
            tpStepEditor.Name = "tpStepEditor";
            tpStepEditor.Size = new Size(192, 72);
            tpStepEditor.TabIndex = 4;
            tpStepEditor.Text = "Step Editor";
            tpStepEditor.UseVisualStyleBackColor = true;
            // 
            // cbNotePreview
            // 
            cbNotePreview.AutoSize = true;
            cbNotePreview.Location = new Point(13, 13);
            cbNotePreview.Name = "cbNotePreview";
            cbNotePreview.Size = new Size(96, 19);
            cbNotePreview.TabIndex = 3;
            cbNotePreview.Text = "Note Preview";
            cbNotePreview.UseVisualStyleBackColor = true;
            cbNotePreview.CheckedChanged += cbNotePreview_CheckedChanged;
            // 
            // grpBoxNotePreview
            // 
            grpBoxNotePreview.Controls.Add(tbNotePreviewVel);
            grpBoxNotePreview.Controls.Add(tbNotePreviewGT);
            grpBoxNotePreview.Controls.Add(tbNotePreviewST);
            grpBoxNotePreview.Controls.Add(label5);
            grpBoxNotePreview.Controls.Add(label4);
            grpBoxNotePreview.Controls.Add(label3);
            grpBoxNotePreview.Location = new Point(6, 15);
            grpBoxNotePreview.Name = "grpBoxNotePreview";
            grpBoxNotePreview.Size = new Size(151, 106);
            grpBoxNotePreview.TabIndex = 4;
            grpBoxNotePreview.TabStop = false;
            // 
            // tbNotePreviewVel
            // 
            tbNotePreviewVel.Location = new Point(38, 77);
            tbNotePreviewVel.Name = "tbNotePreviewVel";
            tbNotePreviewVel.Size = new Size(100, 23);
            tbNotePreviewVel.TabIndex = 3;
            // 
            // tbNotePreviewGT
            // 
            tbNotePreviewGT.Location = new Point(38, 49);
            tbNotePreviewGT.Name = "tbNotePreviewGT";
            tbNotePreviewGT.Size = new Size(100, 23);
            tbNotePreviewGT.TabIndex = 3;
            // 
            // tbNotePreviewST
            // 
            tbNotePreviewST.Location = new Point(38, 20);
            tbNotePreviewST.Name = "tbNotePreviewST";
            tbNotePreviewST.Size = new Size(100, 23);
            tbNotePreviewST.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 80);
            label5.Name = "label5";
            label5.Size = new Size(28, 15);
            label5.TabIndex = 2;
            label5.Text = "Vel :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(7, 52);
            label4.Name = "label4";
            label4.Size = new Size(27, 15);
            label4.TabIndex = 1;
            label4.Text = "GT :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 23);
            label3.Name = "label3";
            label3.Size = new Size(25, 15);
            label3.TabIndex = 0;
            label3.Text = "ST :";
            // 
            // tpReset
            // 
            tpReset.Controls.Add(groupBox2);
            tpReset.Location = new Point(4, 24);
            tpReset.Name = "tpReset";
            tpReset.Size = new Size(192, 72);
            tpReset.TabIndex = 2;
            tpReset.Text = "ResetCommand";
            tpReset.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(btnBeforeSend_Default);
            groupBox2.Controls.Add(tbBeforeSend_Custom);
            groupBox2.Controls.Add(tbBeforeSend_XGReset);
            groupBox2.Controls.Add(label35);
            groupBox2.Controls.Add(label34);
            groupBox2.Controls.Add(label32);
            groupBox2.Controls.Add(tbBeforeSend_GSReset);
            groupBox2.Controls.Add(label33);
            groupBox2.Controls.Add(tbBeforeSend_GMReset);
            groupBox2.Controls.Add(label31);
            groupBox2.Location = new Point(3, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(186, 249);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Before Send";
            // 
            // btnBeforeSend_Default
            // 
            btnBeforeSend_Default.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBeforeSend_Default.Location = new Point(105, 151);
            btnBeforeSend_Default.Name = "btnBeforeSend_Default";
            btnBeforeSend_Default.Size = new Size(75, 23);
            btnBeforeSend_Default.TabIndex = 0;
            btnBeforeSend_Default.Text = "Reset";
            btnBeforeSend_Default.UseVisualStyleBackColor = true;
            btnBeforeSend_Default.Click += btnBeforeSend_Default_Click;
            // 
            // tbBeforeSend_Custom
            // 
            tbBeforeSend_Custom.Location = new Point(105, 122);
            tbBeforeSend_Custom.Name = "tbBeforeSend_Custom";
            tbBeforeSend_Custom.Size = new Size(395, 23);
            tbBeforeSend_Custom.TabIndex = 1;
            // 
            // tbBeforeSend_XGReset
            // 
            tbBeforeSend_XGReset.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbBeforeSend_XGReset.Location = new Point(105, 60);
            tbBeforeSend_XGReset.Name = "tbBeforeSend_XGReset";
            tbBeforeSend_XGReset.Size = new Size(75, 23);
            tbBeforeSend_XGReset.TabIndex = 2;
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Location = new Point(7, 160);
            label35.Name = "label35";
            label35.Size = new Size(151, 30);
            label35.TabIndex = 3;
            label35.Text = "Format:\r\n  (command data(hex)),...;...\r\n";
            // 
            // label34
            // 
            label34.Location = new Point(7, 126);
            label34.Name = "label34";
            label34.Size = new Size(100, 23);
            label34.TabIndex = 4;
            label34.Text = "Custom";
            // 
            // label32
            // 
            label32.Location = new Point(7, 64);
            label32.Name = "label32";
            label32.Size = new Size(100, 23);
            label32.TabIndex = 5;
            label32.Text = "XG SystemOn";
            // 
            // tbBeforeSend_GSReset
            // 
            tbBeforeSend_GSReset.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbBeforeSend_GSReset.Location = new Point(105, 91);
            tbBeforeSend_GSReset.Name = "tbBeforeSend_GSReset";
            tbBeforeSend_GSReset.Size = new Size(75, 23);
            tbBeforeSend_GSReset.TabIndex = 6;
            // 
            // label33
            // 
            label33.Location = new Point(7, 95);
            label33.Name = "label33";
            label33.Size = new Size(100, 23);
            label33.TabIndex = 7;
            label33.Text = "GS Reset";
            // 
            // tbBeforeSend_GMReset
            // 
            tbBeforeSend_GMReset.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbBeforeSend_GMReset.Location = new Point(105, 29);
            tbBeforeSend_GMReset.Name = "tbBeforeSend_GMReset";
            tbBeforeSend_GMReset.Size = new Size(75, 23);
            tbBeforeSend_GMReset.TabIndex = 8;
            // 
            // label31
            // 
            label31.Location = new Point(7, 32);
            label31.Name = "label31";
            label31.Size = new Size(100, 23);
            label31.TabIndex = 9;
            label31.Text = "GM SystemOn";
            // 
            // tpShortcutKey
            // 
            tpShortcutKey.Controls.Add(cbShortcut2StrokeMode);
            tpShortcutKey.Controls.Add(lblSKKey);
            tpShortcutKey.Controls.Add(btnShortcutImport);
            tpShortcutKey.Controls.Add(btnShortcutExport);
            tpShortcutKey.Controls.Add(btnShortcutAllReset);
            tpShortcutKey.Controls.Add(dgvShortCutKey);
            tpShortcutKey.Location = new Point(4, 24);
            tpShortcutKey.Name = "tpShortcutKey";
            tpShortcutKey.Size = new Size(192, 72);
            tpShortcutKey.TabIndex = 3;
            tpShortcutKey.Text = "Shortcut key";
            tpShortcutKey.UseVisualStyleBackColor = true;
            // 
            // cbShortcut2StrokeMode
            // 
            cbShortcut2StrokeMode.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            cbShortcut2StrokeMode.AutoSize = true;
            cbShortcut2StrokeMode.Location = new Point(-186, 48);
            cbShortcut2StrokeMode.Name = "cbShortcut2StrokeMode";
            cbShortcut2StrokeMode.Size = new Size(132, 19);
            cbShortcut2StrokeMode.TabIndex = 5;
            cbShortcut2StrokeMode.Text = "2 Stroke input mode";
            cbShortcut2StrokeMode.UseVisualStyleBackColor = true;
            // 
            // lblSKKey
            // 
            lblSKKey.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblSKKey.AutoSize = true;
            lblSKKey.Location = new Point(17, 48);
            lblSKKey.Name = "lblSKKey";
            lblSKKey.Size = new Size(0, 15);
            lblSKKey.TabIndex = 4;
            // 
            // btnShortcutImport
            // 
            btnShortcutImport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnShortcutImport.Location = new Point(-48, 46);
            btnShortcutImport.Name = "btnShortcutImport";
            btnShortcutImport.Size = new Size(75, 23);
            btnShortcutImport.TabIndex = 3;
            btnShortcutImport.Text = "Import";
            btnShortcutImport.UseVisualStyleBackColor = true;
            btnShortcutImport.Click += btnShortcutImport_Click;
            // 
            // btnShortcutExport
            // 
            btnShortcutExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnShortcutExport.Location = new Point(33, 46);
            btnShortcutExport.Name = "btnShortcutExport";
            btnShortcutExport.Size = new Size(75, 23);
            btnShortcutExport.TabIndex = 2;
            btnShortcutExport.Text = "Export";
            btnShortcutExport.UseVisualStyleBackColor = true;
            btnShortcutExport.Click += btnShortcutExport_Click;
            // 
            // btnShortcutAllReset
            // 
            btnShortcutAllReset.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnShortcutAllReset.Location = new Point(114, 46);
            btnShortcutAllReset.Name = "btnShortcutAllReset";
            btnShortcutAllReset.Size = new Size(75, 23);
            btnShortcutAllReset.TabIndex = 1;
            btnShortcutAllReset.Text = "All default";
            btnShortcutAllReset.UseVisualStyleBackColor = true;
            btnShortcutAllReset.Click += btnShortcutAllDefault_Click;
            // 
            // dgvShortCutKey
            // 
            dgvShortCutKey.AllowUserToAddRows = false;
            dgvShortCutKey.AllowUserToDeleteRows = false;
            dgvShortCutKey.AllowUserToOrderColumns = true;
            dgvShortCutKey.AllowUserToResizeRows = false;
            dgvShortCutKey.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvShortCutKey.Columns.AddRange(new DataGridViewColumn[] { clmNumber, clmCategory, clmFunc, clmDisplayName, clmShift, clmCtrl, clmAlt, clmKey, clmShift2, clmCtrl2, clmAlt2, clmKey2, clmSet, clmClr, clmKBDSpacer });
            dgvShortCutKey.Location = new Point(3, 3);
            dgvShortCutKey.MultiSelect = false;
            dgvShortCutKey.Name = "dgvShortCutKey";
            dgvShortCutKey.RowHeadersVisible = false;
            dgvShortCutKey.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvShortCutKey.Size = new Size(186, 37);
            dgvShortCutKey.TabIndex = 0;
            dgvShortCutKey.CellContentClick += dgvShortCutKey_CellContentClick;
            // 
            // clmNumber
            // 
            clmNumber.HeaderText = "Number";
            clmNumber.Name = "clmNumber";
            clmNumber.ReadOnly = true;
            clmNumber.Visible = false;
            // 
            // clmCategory
            // 
            clmCategory.HeaderText = "Category";
            clmCategory.Name = "clmCategory";
            clmCategory.ReadOnly = true;
            // 
            // clmFunc
            // 
            clmFunc.HeaderText = "Function";
            clmFunc.Name = "clmFunc";
            clmFunc.ReadOnly = true;
            clmFunc.Visible = false;
            // 
            // clmDisplayName
            // 
            clmDisplayName.HeaderText = "Function";
            clmDisplayName.Name = "clmDisplayName";
            clmDisplayName.ReadOnly = true;
            // 
            // clmShift
            // 
            clmShift.HeaderText = "Shift";
            clmShift.Name = "clmShift";
            clmShift.ReadOnly = true;
            clmShift.Resizable = DataGridViewTriState.False;
            clmShift.Width = 40;
            // 
            // clmCtrl
            // 
            clmCtrl.HeaderText = "Ctrl";
            clmCtrl.Name = "clmCtrl";
            clmCtrl.ReadOnly = true;
            clmCtrl.Resizable = DataGridViewTriState.False;
            clmCtrl.Width = 40;
            // 
            // clmAlt
            // 
            clmAlt.HeaderText = "Alt";
            clmAlt.Name = "clmAlt";
            clmAlt.ReadOnly = true;
            clmAlt.Resizable = DataGridViewTriState.False;
            clmAlt.Width = 40;
            // 
            // clmKey
            // 
            clmKey.HeaderText = "Key";
            clmKey.Name = "clmKey";
            clmKey.ReadOnly = true;
            clmKey.Width = 50;
            // 
            // clmShift2
            // 
            clmShift2.HeaderText = "Shift2";
            clmShift2.Name = "clmShift2";
            clmShift2.ReadOnly = true;
            clmShift2.Resizable = DataGridViewTriState.False;
            clmShift2.Width = 40;
            // 
            // clmCtrl2
            // 
            clmCtrl2.HeaderText = "Ctrl 2";
            clmCtrl2.Name = "clmCtrl2";
            clmCtrl2.ReadOnly = true;
            clmCtrl2.Resizable = DataGridViewTriState.False;
            clmCtrl2.Width = 40;
            // 
            // clmAlt2
            // 
            clmAlt2.HeaderText = "Alt 2";
            clmAlt2.Name = "clmAlt2";
            clmAlt2.ReadOnly = true;
            clmAlt2.Resizable = DataGridViewTriState.False;
            clmAlt2.Width = 40;
            // 
            // clmKey2
            // 
            clmKey2.HeaderText = "Key 2";
            clmKey2.Name = "clmKey2";
            clmKey2.ReadOnly = true;
            clmKey2.Width = 50;
            // 
            // clmSet
            // 
            clmSet.HeaderText = "Set";
            clmSet.Name = "clmSet";
            clmSet.Resizable = DataGridViewTriState.False;
            clmSet.Text = "Set";
            clmSet.Width = 40;
            // 
            // clmClr
            // 
            clmClr.HeaderText = "Clr";
            clmClr.Name = "clmClr";
            clmClr.Resizable = DataGridViewTriState.False;
            clmClr.Text = "Clr";
            clmClr.Width = 40;
            // 
            // clmKBDSpacer
            // 
            clmKBDSpacer.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            clmKBDSpacer.HeaderText = "";
            clmKBDSpacer.Name = "clmKBDSpacer";
            clmKBDSpacer.ReadOnly = true;
            clmKBDSpacer.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // btnOK
            // 
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOK.Location = new Point(372, 566);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 1;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnAssociate
            // 
            btnAssociate.Location = new Point(12, 12);
            btnAssociate.Name = "btnAssociate";
            btnAssociate.Size = new Size(150, 23);
            btnAssociate.TabIndex = 0;
            btnAssociate.Text = "Associate .rmc files";
            btnAssociate.UseVisualStyleBackColor = true;
            btnAssociate.Click += btnAssociate_Click;
            // 
            // tpOther
            // 
            tpOther.Controls.Add(btnAssociate);
            tpOther.Location = new Point(4, 24);
            tpOther.Name = "tpOther";
            tpOther.Size = new Size(512, 520);
            tpOther.TabIndex = 6;
            tpOther.Text = "Other";
            tpOther.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(453, 566);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // clmLatencyA
            // 
            clmLatencyA.HeaderText = "Latency(ms)";
            clmLatencyA.Name = "clmLatencyA";
            clmLatencyA.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmLatencyA.Width = 80;
            // 
            // clmLatencyB
            // 
            clmLatencyB.HeaderText = "Latency(ms)";
            clmLatencyB.Name = "clmLatencyB";
            clmLatencyB.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmLatencyB.Width = 80;
            // 
            // clmLatencyC
            // 
            clmLatencyC.HeaderText = "Latency(ms)";
            clmLatencyC.Name = "clmLatencyC";
            clmLatencyC.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmLatencyC.Width = 80;
            // 
            // clmLatencyD
            // 
            clmLatencyD.HeaderText = "Latency(ms)";
            clmLatencyD.Name = "clmLatencyD";
            clmLatencyD.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmLatencyD.Width = 80;
            // 
            // clmLatencyE
            // 
            clmLatencyE.HeaderText = "Latency(ms)";
            clmLatencyE.Name = "clmLatencyE";
            clmLatencyE.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmLatencyE.Width = 80;
            // 
            // clmLatencyF
            // 
            clmLatencyF.HeaderText = "Latency(ms)";
            clmLatencyF.Name = "clmLatencyF";
            clmLatencyF.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmLatencyF.Width = 80;
            // 
            // clmLatencyG
            // 
            clmLatencyG.HeaderText = "Latency(ms)";
            clmLatencyG.Name = "clmLatencyG";
            clmLatencyG.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmLatencyG.Width = 80;
            // 
            // frmSetting
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(544, 601);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(tcSetting);
            MinimumSize = new Size(560, 640);
            Name = "frmSetting";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Setting";
            tcSetting.ResumeLayout(false);
            tpOther.ResumeLayout(false);
            tpOutput.ResumeLayout(false);
            tbcDeviceCategory.ResumeLayout(false);
            tpMIDIOut.ResumeLayout(false);
            scMIDIOutSplit.Panel1.ResumeLayout(false);
            scMIDIOutSplit.Panel1.PerformLayout();
            scMIDIOutSplit.Panel2.ResumeLayout(false);
            scMIDIOutSplit.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)scMIDIOutSplit).EndInit();
            scMIDIOutSplit.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutPallet).EndInit();
            tbcMIDIOutList.ResumeLayout(false);
            tpA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListA).EndInit();
            tpB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListB).EndInit();
            tpC.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListC).EndInit();
            tpD.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListD).EndInit();
            tpE.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListE).EndInit();
            tpF.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListF).EndInit();
            tpG.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMIDIoutListG).EndInit();
            tpMIDIIN.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMIDIinPallet).EndInit();
            tbcMIDIinList.ResumeLayout(false);
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMIDIinListA).EndInit();
            tpAudio.ResumeLayout(false);
            tpPlayer.ResumeLayout(false);
            tpPlayer.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tpStepEditor.ResumeLayout(false);
            tpStepEditor.PerformLayout();
            grpBoxNotePreview.ResumeLayout(false);
            grpBoxNotePreview.PerformLayout();
            tpReset.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            tpShortcutKey.ResumeLayout(false);
            tpShortcutKey.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShortCutKey).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tcSetting;
        private TabPage tpOutput;
        private TabPage tpAudio;
        private AudioSettingPanel audioPanel;
        private Button btnOK;
        private Button btnAssociate;
        private TabPage tpOther;
        private Button btnCancel;
        private TabControl tbcDeviceCategory;
        private TabPage tpMIDIOut;
        private TabPage tpMIDIIN;
        private SplitContainer scMIDIOutSplit;
        private Label label16;
        private DataGridView dgvMIDIoutPallet;
        private DataGridViewTextBoxColumn clmID;
        private DataGridViewTextBoxColumn clmDeviceName;
        private DataGridViewTextBoxColumn clmManufacturer;
        private DataGridViewTextBoxColumn clmSpacer;
        private TabControl tbcMIDIOutList;
        private TabPage tpA;
        private DataGridView dgvMIDIoutListA;
        private Button btnUPMIDIOut_A;
        private Button btnDownMIDIOut_A;
        private Button btnAddVSTiOut;
        private Label label18;
        private Button btnAddMIDIout;
        private Button btnSubMIDIout;
        private SplitContainer splitContainer1;
        private Label label1;
        private DataGridView dgvMIDIinPallet;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private TabControl tbcMIDIinList;
        private TabPage tabPage3;
        private DataGridView dgvMIDIinListA;
        private Button btnUPMIDIin_A;
        private Button btnDownMIDIin_A;
        private Button btnAddVSTiIn;
        private Label label2;
        private Button btnAddMIDIin;
        private Button btnSubMIDIin;
        private TabPage tpB;
        private TabPage tpC;
        private TabPage tpD;
        private TabPage tpE;
        private TabPage tpF;
        private TabPage tpG;
        private DataGridView dgvMIDIoutListB;
        private DataGridView dgvMIDIoutListC;
        private DataGridView dgvMIDIoutListD;
        private DataGridView dgvMIDIoutListE;
        private DataGridView dgvMIDIoutListF;
        private DataGridView dgvMIDIoutListG;
        private Button btnUPMIDIOut_B;
        private Button btnDownMIDIOut_B;
        private Button btnUPMIDIOut_C;
        private Button btnDownMIDIOut_C;
        private Button btnUPMIDIOut_D;
        private Button btnDownMIDIOut_D;
        private Button btnUPMIDIOut_E;
        private Button btnDownMIDIOut_E;
        private Button button9;
        private Button btnDownMIDIOut_F;
        private Button btnUPMIDIOut_G;
        private Button btnDownMIDIOut_G;
        private TabPage tpPlayer;
        private CheckBox cbRCPMuteMode;
        private GroupBox groupBox1;
        private RadioButton rbSlow;
        private RadioButton rbMiddle;
        private RadioButton rbFast;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewCheckBoxColumn clmIsVST;
        private DataGridViewTextBoxColumn clmFileName;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn clmAka;
        private DataGridViewComboBoxColumn clmTypeA;
        private DataGridViewTextBoxColumn clmLatencyA;
        private DataGridViewTextBoxColumn clmLatencyB;
        private DataGridViewTextBoxColumn clmLatencyC;
        private DataGridViewTextBoxColumn clmLatencyD;
        private DataGridViewTextBoxColumn clmLatencyE;
        private DataGridViewTextBoxColumn clmLatencyF;
        private DataGridViewTextBoxColumn clmLatencyG;
        private DataGridViewComboBoxColumn clmBeforeSendA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn16;
        private DataGridViewTextBoxColumn clmAkaB;
        private DataGridViewComboBoxColumn clmTypeB;
        private DataGridViewComboBoxColumn clmBeforeSendB;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn17;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn18;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn19;
        private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn20;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn21;
        private DataGridViewTextBoxColumn clmAkaC;
        private DataGridViewComboBoxColumn clmTypeC;
        private DataGridViewComboBoxColumn clmBeforeSendC;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn22;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn23;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn24;
        private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn25;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn26;
        private DataGridViewTextBoxColumn clmAkaD;
        private DataGridViewComboBoxColumn clmTypeD;
        private DataGridViewComboBoxColumn clmBeforeSendD;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn27;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn28;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn29;
        private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn30;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn31;
        private DataGridViewTextBoxColumn clmAkaE;
        private DataGridViewComboBoxColumn clmTypeE;
        private DataGridViewComboBoxColumn clmBeforeSendE;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn32;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn33;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn34;
        private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn35;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn36;
        private DataGridViewTextBoxColumn clmAkaF;
        private DataGridViewComboBoxColumn clmTypeF;
        private DataGridViewComboBoxColumn clmBeforeSendF;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn37;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn38;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn39;
        private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn7;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn40;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn41;
        private DataGridViewTextBoxColumn clmAkaG;
        private DataGridViewComboBoxColumn clmTypeG;
        private DataGridViewComboBoxColumn clmBeforeSendG;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn42;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn43;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private DataGridViewTextBoxColumn clmAkaIn;
        private DataGridViewComboBoxColumn clmTypeInA;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private TabPage tpReset;
        private GroupBox groupBox2;
        private Button btnBeforeSend_Default;
        private TextBox tbBeforeSend_Custom;
        private TextBox tbBeforeSend_XGReset;
        private Label label34;
        private Label label35;
        private Label label32;
        private TextBox tbBeforeSend_GSReset;
        private Label label33;
        private TextBox tbBeforeSend_GMReset;
        private Label label31;
        private GroupBox groupBox3;
        private RadioButton rbMeasurePlay_Control;
        private RadioButton rbMeasurePlay_Quick;
        private TabPage tpShortcutKey;
        private DataGridView dgvShortCutKey;
        private Button btnShortcutAllReset;
        private Button btnShortcutImport;
        private Button btnShortcutExport;
        private Label lblSKKey;
        private CheckBox cbShortcut2StrokeMode;
        private DataGridViewTextBoxColumn clmNumber;
        private DataGridViewTextBoxColumn clmCategory;
        private DataGridViewTextBoxColumn clmFunc;
        private DataGridViewTextBoxColumn clmDisplayName;
        private DataGridViewCheckBoxColumn clmShift;
        private DataGridViewCheckBoxColumn clmCtrl;
        private DataGridViewCheckBoxColumn clmAlt;
        private DataGridViewTextBoxColumn clmKey;
        private DataGridViewCheckBoxColumn clmShift2;
        private DataGridViewCheckBoxColumn clmCtrl2;
        private DataGridViewCheckBoxColumn clmAlt2;
        private DataGridViewTextBoxColumn clmKey2;
        private DataGridViewButtonColumn clmSet;
        private DataGridViewButtonColumn clmClr;
        private DataGridViewTextBoxColumn clmKBDSpacer;
        private CheckBox cbNotePreview;
        private TabPage tpStepEditor;
        private GroupBox grpBoxNotePreview;
        private TextBox tbNotePreviewVel;
        private TextBox tbNotePreviewGT;
        private TextBox tbNotePreviewST;
        private Label label5;
        private Label label4;
        private Label label3;
    }
}