using Remcoposer64.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Remcoposer64.SysExEditorPanel
{
    public partial class frmDisplayLetter : Form
    {
        public string DisplayText
        {
            get
            {
                return tbDisplayLetter.Text;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsGS
        {
            get
            {
                return rbGS.Checked;
            }
            set
            {
                rbGS.Checked = value;
                rbXG.Checked = !value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Message { get; internal set; }

        public frmDisplayLetter()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!CheckText())
            {
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private bool CheckText()
        {
            string text = tbDisplayLetter.Text;

            if (text.Length > 32)
            {
                WinApi.Beep();
                Remcoposer64.Common.CenteredMessageBox.Show(this,
                    "Please enter up to 32 characters.",
                    "Display Letter",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            foreach (char c in text)
            {
                if (c < 0x20 || c > 0x7F)
                {
                    WinApi.Beep();
                    Remcoposer64.Common.CenteredMessageBox.Show(this,
                        "Only ASCII characters may be used.",
                        "Display Letter",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }
            }

            return true;
        }

        private void frmDisplayLetter_Shown(object sender, EventArgs e)
        {
            tbDisplayLetter.Text = Message;
        }
    }
}
