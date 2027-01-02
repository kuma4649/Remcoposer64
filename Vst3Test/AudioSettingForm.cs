namespace Vst3Test
{
    /// <summary>
    /// 試作用の設定ダイアログ。OK を押すと渡された設定を書き換える。
    /// </summary>
    internal sealed class AudioSettingForm : Form
    {
        public AudioSettingForm(OutputDevice setting)
        {
            Text = "Audio Settings";
            ClientSize = new Size(480, 340);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            var panel = new AudioSettingPanel { Dock = DockStyle.Fill };
            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                Padding = new Padding(8),
            };
            var btnCancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
            var btnOk = new Button { Text = "OK", DialogResult = DialogResult.OK };
            buttons.Controls.AddRange(new Control[] { btnCancel, btnOk });

            Controls.Add(panel);
            Controls.Add(buttons);
            AcceptButton = btnOk;
            CancelButton = btnCancel;

            panel.LoadFrom(setting);
            btnOk.Click += (s, e) => panel.SaveTo(setting);
        }
    }
}
