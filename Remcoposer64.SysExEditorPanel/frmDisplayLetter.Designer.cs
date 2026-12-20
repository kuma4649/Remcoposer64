namespace Remcoposer64.SysExEditorPanel
{
    partial class frmDisplayLetter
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
            tbDisplayLetter = new TextBox();
            rbGS = new RadioButton();
            rbXG = new RadioButton();
            label1 = new Label();
            btnOK = new Button();
            btnCancel = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // tbDisplayLetter
            // 
            tbDisplayLetter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbDisplayLetter.Location = new Point(36, 27);
            tbDisplayLetter.Name = "tbDisplayLetter";
            tbDisplayLetter.Size = new Size(338, 23);
            tbDisplayLetter.TabIndex = 0;
            // 
            // rbGS
            // 
            rbGS.AutoSize = true;
            rbGS.Checked = true;
            rbGS.Location = new Point(38, 71);
            rbGS.Name = "rbGS";
            rbGS.Size = new Size(39, 19);
            rbGS.TabIndex = 1;
            rbGS.TabStop = true;
            rbGS.Text = "GS";
            rbGS.UseVisualStyleBackColor = true;
            // 
            // rbXG
            // 
            rbXG.AutoSize = true;
            rbXG.Location = new Point(83, 71);
            rbXG.Name = "rbXG";
            rbXG.Size = new Size(40, 19);
            rbXG.TabIndex = 2;
            rbXG.Text = "XG";
            rbXG.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(81, 15);
            label1.TabIndex = 3;
            label1.Text = "Display letter :";
            // 
            // btnOK
            // 
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOK.Location = new Point(218, 88);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 4;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(299, 87);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 53);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 3;
            label2.Text = "SysEx type:";
            // 
            // frmDisplayLetter
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(383, 117);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rbXG);
            Controls.Add(rbGS);
            Controls.Add(tbDisplayLetter);
            Name = "frmDisplayLetter";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Input Display Letter";
            Shown += frmDisplayLetter_Shown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox tbDisplayLetter;
        private RadioButton rbGS;
        private RadioButton rbXG;
        private Label label1;
        private Button btnOK;
        private Button btnCancel;
        private Label label2;
    }
}