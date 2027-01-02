namespace Remcoposer64.App.form
{
    partial class AudioSettingPanel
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rbWaveOut = new RadioButton();
            cmbWaveOut = new ComboBox();
            rbDirectSound = new RadioButton();
            cmbDirectSound = new ComboBox();
            rbWasapi = new RadioButton();
            cmbWasapi = new ComboBox();
            pnlWasapiMode = new Panel();
            rbShare = new RadioButton();
            rbExclusive = new RadioButton();
            rbAsio = new RadioButton();
            cmbAsio = new ComboBox();
            btnAsioPanel = new Button();
            lblLatency = new Label();
            cmbLatency = new ComboBox();
            lblSampleRate = new Label();
            cmbSampleRate = new ComboBox();
            pnlWasapiMode.SuspendLayout();
            SuspendLayout();
            // 
            // rbWaveOut
            // 
            rbWaveOut.AutoSize = true;
            rbWaveOut.Location = new Point(16, 16);
            rbWaveOut.Name = "rbWaveOut";
            rbWaveOut.Size = new Size(76, 19);
            rbWaveOut.TabIndex = 0;
            rbWaveOut.Text = "WaveOut";
            rbWaveOut.CheckedChanged += OutputType_CheckedChanged;
            // 
            // cmbWaveOut
            // 
            cmbWaveOut.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWaveOut.FormattingEnabled = true;
            cmbWaveOut.Location = new Point(130, 14);
            cmbWaveOut.Name = "cmbWaveOut";
            cmbWaveOut.Size = new Size(360, 23);
            cmbWaveOut.TabIndex = 1;
            // 
            // rbDirectSound
            // 
            rbDirectSound.AutoSize = true;
            rbDirectSound.Location = new Point(16, 48);
            rbDirectSound.Name = "rbDirectSound";
            rbDirectSound.Size = new Size(89, 19);
            rbDirectSound.TabIndex = 2;
            rbDirectSound.Text = "DirectSound";
            rbDirectSound.CheckedChanged += OutputType_CheckedChanged;
            // 
            // cmbDirectSound
            // 
            cmbDirectSound.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDirectSound.FormattingEnabled = true;
            cmbDirectSound.Location = new Point(130, 46);
            cmbDirectSound.Name = "cmbDirectSound";
            cmbDirectSound.Size = new Size(360, 23);
            cmbDirectSound.TabIndex = 3;
            // 
            // rbWasapi
            // 
            rbWasapi.AutoSize = true;
            rbWasapi.Location = new Point(16, 80);
            rbWasapi.Name = "rbWasapi";
            rbWasapi.Size = new Size(69, 19);
            rbWasapi.TabIndex = 4;
            rbWasapi.Text = "WASAPI";
            rbWasapi.CheckedChanged += OutputType_CheckedChanged;
            // 
            // cmbWasapi
            // 
            cmbWasapi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWasapi.FormattingEnabled = true;
            cmbWasapi.Location = new Point(130, 78);
            cmbWasapi.Name = "cmbWasapi";
            cmbWasapi.Size = new Size(360, 23);
            cmbWasapi.TabIndex = 5;
            // 
            // pnlWasapiMode
            // 
            pnlWasapiMode.Controls.Add(rbShare);
            pnlWasapiMode.Controls.Add(rbExclusive);
            pnlWasapiMode.Location = new Point(130, 106);
            pnlWasapiMode.Name = "pnlWasapiMode";
            pnlWasapiMode.Size = new Size(240, 26);
            pnlWasapiMode.TabIndex = 6;
            // 
            // rbShare
            // 
            rbShare.AutoSize = true;
            rbShare.Location = new Point(3, 3);
            rbShare.Name = "rbShare";
            rbShare.Size = new Size(63, 19);
            rbShare.TabIndex = 0;
            rbShare.Text = "Shared";
            // 
            // rbExclusive
            // 
            rbExclusive.AutoSize = true;
            rbExclusive.Location = new Point(90, 3);
            rbExclusive.Name = "rbExclusive";
            rbExclusive.Size = new Size(73, 19);
            rbExclusive.TabIndex = 1;
            rbExclusive.Text = "Exclusive";
            // 
            // rbAsio
            // 
            rbAsio.AutoSize = true;
            rbAsio.Location = new Point(16, 144);
            rbAsio.Name = "rbAsio";
            rbAsio.Size = new Size(50, 19);
            rbAsio.TabIndex = 7;
            rbAsio.Text = "ASIO";
            rbAsio.CheckedChanged += OutputType_CheckedChanged;
            // 
            // cmbAsio
            // 
            cmbAsio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsio.FormattingEnabled = true;
            cmbAsio.Location = new Point(130, 142);
            cmbAsio.Name = "cmbAsio";
            cmbAsio.Size = new Size(360, 23);
            cmbAsio.TabIndex = 8;
            // 
            // btnAsioPanel
            // 
            btnAsioPanel.Location = new Point(130, 172);
            btnAsioPanel.Name = "btnAsioPanel";
            btnAsioPanel.Size = new Size(150, 25);
            btnAsioPanel.TabIndex = 9;
            btnAsioPanel.Text = "ASIO Control Panel";
            btnAsioPanel.UseVisualStyleBackColor = true;
            btnAsioPanel.Click += btnAsioPanel_Click;
            // 
            // lblLatency
            // 
            lblLatency.AutoSize = true;
            lblLatency.Location = new Point(16, 218);
            lblLatency.Name = "lblLatency";
            lblLatency.Size = new Size(77, 15);
            lblLatency.TabIndex = 10;
            lblLatency.Text = "Latency (ms)";
            // 
            // cmbLatency
            // 
            cmbLatency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLatency.FormattingEnabled = true;
            cmbLatency.Location = new Point(130, 214);
            cmbLatency.Name = "cmbLatency";
            cmbLatency.Size = new Size(90, 23);
            cmbLatency.TabIndex = 11;
            // 
            // lblSampleRate
            // 
            lblSampleRate.AutoSize = true;
            lblSampleRate.Location = new Point(16, 250);
            lblSampleRate.Name = "lblSampleRate";
            lblSampleRate.Size = new Size(72, 15);
            lblSampleRate.TabIndex = 12;
            lblSampleRate.Text = "Sample rate";
            // 
            // cmbSampleRate
            // 
            cmbSampleRate.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSampleRate.FormattingEnabled = true;
            cmbSampleRate.Location = new Point(130, 246);
            cmbSampleRate.Name = "cmbSampleRate";
            cmbSampleRate.Size = new Size(90, 23);
            cmbSampleRate.TabIndex = 13;
            // 
            // AudioSettingPanel
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(rbWaveOut);
            Controls.Add(cmbWaveOut);
            Controls.Add(rbDirectSound);
            Controls.Add(cmbDirectSound);
            Controls.Add(rbWasapi);
            Controls.Add(cmbWasapi);
            Controls.Add(pnlWasapiMode);
            Controls.Add(rbAsio);
            Controls.Add(cmbAsio);
            Controls.Add(btnAsioPanel);
            Controls.Add(lblLatency);
            Controls.Add(cmbLatency);
            Controls.Add(lblSampleRate);
            Controls.Add(cmbSampleRate);
            Name = "AudioSettingPanel";
            Size = new Size(508, 300);
            pnlWasapiMode.ResumeLayout(false);
            pnlWasapiMode.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RadioButton rbWaveOut;
        private ComboBox cmbWaveOut;
        private RadioButton rbDirectSound;
        private ComboBox cmbDirectSound;
        private RadioButton rbWasapi;
        private ComboBox cmbWasapi;
        private Panel pnlWasapiMode;
        private RadioButton rbShare;
        private RadioButton rbExclusive;
        private RadioButton rbAsio;
        private ComboBox cmbAsio;
        private Button btnAsioPanel;
        private Label lblLatency;
        private ComboBox cmbLatency;
        private Label lblSampleRate;
        private ComboBox cmbSampleRate;
    }
}
