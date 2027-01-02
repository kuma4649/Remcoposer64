using NAudio.Vst3;

namespace Vst3Test
{
    /// <summary>
    /// プラグインの設定画面を貼り付けるウィンドウ
    /// </summary>
    internal sealed class EditorForm : Form
    {
        private Vst3PluginView view;

        public EditorForm(Vst3PluginView view, string title)
        {
            this.view = view;

            Text = title;

            // ウィンドウの枠ではサイズを変えない (Vital は追従できなかった)。
            // 大きさの変更はプラグイン側の操作に任せて、要求されたサイズに合わせる
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
        }

        // Show() の後に呼ぶ (失敗した例外を呼び出し元で受け取れるように)
        public void AttachView()
        {
            // 貼り付けの途中でサイズを要求してくるので、先に受け取れるようにしておく
            view.Resized += View_Resized;
            view.AttachTo(Handle, DeviceDpi / 96f);
            ApplySize(view.GetSize());
            CenterToParent();
        }

        private void View_Resized(object sender, Vst3ViewSize size) => ApplySize(size);

        // プラグインが希望するサイズにウィンドウを合わせる
        private void ApplySize(Vst3ViewSize size)
        {
            if (size.Width <= 0 || size.Height <= 0) return;

            ClientSize = new Size(size.Width, size.Height);
        }

        // ウィンドウが破棄される前に、設定画面を切り離す
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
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
