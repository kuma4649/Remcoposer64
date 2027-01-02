using NAudio.Vst3;
using Remcoposer64.Core;

namespace Remcoposer64.App.form
{
    /// <summary>
    /// VSTi の設定画面を貼り付けるウィンドウ。上の段にテスト音のボタンがある
    /// </summary>
    internal sealed class frmVstiEditor : Form
    {
        private const int MiddleC = 60;
        private const int BarHeight = 32;

        private readonly Panel pnlBar = new() { Dock = DockStyle.Top };
        private readonly Panel pnlView = new() { Dock = DockStyle.Fill };
        private readonly NumericUpDown numChannel = new() { Minimum = 1, Maximum = 16, Value = 1, Width = 50 };
        private readonly Button btnTest = new() { Text = "Play C (hold)", AutoSize = true };
        private readonly VstiInstance instance;
        private Vst3PluginView view;
        private int noteChannel = -1;

        public frmVstiEditor(VstiInstance instance)
        {
            this.instance = instance;
            Icon = Remcoposer64.Common.Common.AppIcon;

            Text = $"{instance.Item.Name} - {instance.Item.PluginName}";
            // ウィンドウの枠ではサイズを変えない (プラグイン側の操作に任せる)
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(360, BarHeight);

            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            flow.Controls.Add(new Label { Text = "Channel", AutoSize = true, Margin = new Padding(6, 8, 3, 0) });
            numChannel.Margin = new Padding(3, 5, 8, 0);
            flow.Controls.Add(numChannel);
            flow.Controls.Add(btnTest);
            pnlBar.Controls.Add(flow);
            pnlBar.Height = BarHeight;

            Controls.Add(pnlView);
            Controls.Add(pnlBar);

            btnTest.MouseDown += (s, e) =>
            {
                noteChannel = (int)numChannel.Value - 1;
                instance.Plugin.SendNoteOn(MiddleC, 0.8f, noteChannel);
            };
            btnTest.MouseUp += (s, e) => NoteOff();
        }

        private void NoteOff()
        {
            if (noteChannel < 0) return;
            instance.Plugin.SendNoteOff(MiddleC, 0f, noteChannel);
            noteChannel = -1;
        }

        // Show() の後に呼ぶ。設定画面が無いプラグインは、上の段だけになる
        public void AttachView()
        {
            string currentDirectory = Environment.CurrentDirectory;
            try
            {
                view = instance.Plugin.CreateView();
                if (view != null)
                {
                    // 貼り付けの途中でサイズを要求してくるので、先に受け取れるようにしておく
                    view.Resized += View_Resized;
                    view.AttachTo(pnlView.Handle, DeviceDpi / 96f);
                    ApplySize(view.GetSize());
                }
                CenterToParent();
            }
            finally
            {
                Environment.CurrentDirectory = currentDirectory;
            }
        }

        private void View_Resized(object sender, Vst3ViewSize size) => ApplySize(size);

        private void ApplySize(Vst3ViewSize size)
        {
            if (size.Width <= 0 || size.Height <= 0) return;
            ClientSize = new Size(size.Width, size.Height + BarHeight);
        }

        // ウィンドウが破棄される前に、設定画面を切り離す
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            NoteOff();
            if (view != null)
            {
                view.Resized -= View_Resized;
                view.Dispose();
                view = null;
            }
            base.OnFormClosed(e);
        }
    }
}
