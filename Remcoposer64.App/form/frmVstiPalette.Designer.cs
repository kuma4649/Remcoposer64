namespace Remcoposer64.App.form
{
    partial class frmVstiPalette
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
            pnlButtons = new Panel();
            btnAdd = new Button();
            btnDelete = new Button();
            btnUp = new Button();
            btnDown = new Button();
            dgvPalette = new DataGridView();
            clmNo = new DataGridViewTextBoxColumn();
            clmName = new DataGridViewTextBoxColumn();
            clmPlugin = new DataGridViewComboBoxColumn();
            clmEdit = new DataGridViewButtonColumn();
            clmVolume = new DataGridViewTextBoxColumn();
            clmBypass = new DataGridViewCheckBoxColumn();
            clmAutoLatency = new DataGridViewTextBoxColumn();
            clmAdjust = new DataGridViewTextBoxColumn();
            pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPalette).BeginInit();
            SuspendLayout();
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnAdd);
            pnlButtons.Controls.Add(btnDelete);
            pnlButtons.Controls.Add(btnUp);
            pnlButtons.Controls.Add(btnDown);
            pnlButtons.Dock = DockStyle.Top;
            pnlButtons.Location = new Point(0, 0);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(694, 33);
            pnlButtons.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(4, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(60, 25);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(68, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(60, 25);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnUp
            // 
            btnUp.Location = new Point(140, 4);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(32, 25);
            btnUp.TabIndex = 2;
            btnUp.Text = "↑";
            btnUp.UseVisualStyleBackColor = true;
            // 
            // btnDown
            // 
            btnDown.Location = new Point(176, 4);
            btnDown.Name = "btnDown";
            btnDown.Size = new Size(32, 25);
            btnDown.TabIndex = 3;
            btnDown.Text = "↓";
            btnDown.UseVisualStyleBackColor = true;
            // 
            // dgvPalette
            // 
            dgvPalette.AllowUserToAddRows = false;
            dgvPalette.AllowUserToDeleteRows = false;
            dgvPalette.AllowUserToResizeRows = false;
            dgvPalette.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPalette.Columns.AddRange(new DataGridViewColumn[] { clmNo, clmPlugin, clmName, clmEdit, clmVolume, clmBypass, clmAutoLatency, clmAdjust });
            dgvPalette.Dock = DockStyle.Fill;
            dgvPalette.EditMode = DataGridViewEditMode.EditOnEnter;
            dgvPalette.Location = new Point(0, 33);
            dgvPalette.MultiSelect = false;
            dgvPalette.Name = "dgvPalette";
            dgvPalette.RowHeadersVisible = false;
            dgvPalette.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPalette.Size = new Size(694, 188);
            dgvPalette.TabIndex = 1;
            // 
            // clmNo
            // 
            clmNo.HeaderText = "No.";
            clmNo.Name = "clmNo";
            clmNo.ReadOnly = true;
            clmNo.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmNo.Width = 40;
            // 
            // clmName
            // 
            clmName.HeaderText = "Alias";
            clmName.Name = "clmName";
            clmName.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmName.Width = 130;
            // 
            // clmPlugin
            // 
            clmPlugin.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            clmPlugin.HeaderText = "VSTi";
            clmPlugin.Name = "clmPlugin";
            // 
            // clmEdit
            // 
            clmEdit.HeaderText = "Edit";
            clmEdit.Name = "clmEdit";
            clmEdit.Text = "Edit";
            clmEdit.UseColumnTextForButtonValue = true;
            clmEdit.Width = 50;
            // 
            // clmVolume
            // 
            clmVolume.HeaderText = "Vol(%)";
            clmVolume.Name = "clmVolume";
            clmVolume.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmVolume.Width = 55;
            // 
            // clmBypass
            // 
            clmBypass.HeaderText = "BYPASS";
            clmBypass.Name = "clmBypass";
            clmBypass.Width = 60;
            // 
            // clmAutoLatency
            // 
            clmAutoLatency.HeaderText = "Auto(ms)";
            clmAutoLatency.Name = "clmAutoLatency";
            clmAutoLatency.ReadOnly = true;
            clmAutoLatency.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmAutoLatency.Width = 65;
            // 
            // clmAdjust
            // 
            clmAdjust.HeaderText = "Adjust(ms)";
            clmAdjust.Name = "clmAdjust";
            clmAdjust.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmAdjust.Width = 75;
            // 
            // frmVstiPalette
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(694, 221);
            Controls.Add(dgvPalette);
            Controls.Add(pnlButtons);
            Name = "frmVstiPalette";
            Text = "VSTi Palette";
            FormClosed += frmVstiPalette_FormClosed;
            pnlButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPalette).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlButtons;
        private Button btnAdd;
        private Button btnDelete;
        private Button btnUp;
        private Button btnDown;
        private DataGridView dgvPalette;
        private DataGridViewTextBoxColumn clmNo;
        private DataGridViewTextBoxColumn clmName;
        private DataGridViewComboBoxColumn clmPlugin;
        private DataGridViewButtonColumn clmEdit;
        private DataGridViewTextBoxColumn clmVolume;
        private DataGridViewCheckBoxColumn clmBypass;
        private DataGridViewTextBoxColumn clmAutoLatency;
        private DataGridViewTextBoxColumn clmAdjust;
    }
}
