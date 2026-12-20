using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Remcoposer64.Common
{
    public static class CenteredMessageBox
    {
        private const int WH_CBT = 5;
        private const int HCBT_ACTIVATE = 5;

        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;

        private delegate IntPtr HookProc(
            int code,
            IntPtr wParam,
            IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [DllImport("user32.dll", EntryPoint = "SetWindowsHookExW",
            SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(
            int idHook,
            HookProc callback,
            IntPtr hInstance,
            uint threadId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hook);

        [DllImport("user32.dll")]
        private static extern IntPtr CallNextHookEx(
            IntPtr hook,
            int code,
            IntPtr wParam,
            IntPtr lParam);

        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(
            IntPtr hWnd,
            out RECT rect);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowPos(
            IntPtr hWnd,
            IntPtr hWndInsertAfter,
            int x,
            int y,
            int cx,
            int cy,
            uint flags);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(
            IntPtr hWnd,
            StringBuilder className,
            int maxCount);

        private sealed class CenterHook : IDisposable
        {
            private readonly RECT ownerRect;
            private readonly Rectangle workingArea;
            private readonly HookProc hookProc;
            private IntPtr hook;
            private bool centered;

            public CenterHook(IWin32Window owner)
            {
                if (!GetWindowRect(owner.Handle, out ownerRect))
                    throw new Win32Exception(Marshal.GetLastWin32Error());

                workingArea = Screen.FromHandle(owner.Handle).WorkingArea;

                hookProc = HookCallback;

                hook = SetWindowsHookEx(
                    WH_CBT,
                    hookProc,
                    IntPtr.Zero,
                    GetCurrentThreadId());

                if (hook == IntPtr.Zero)
                    throw new Win32Exception(Marshal.GetLastWin32Error());
            }

            private IntPtr HookCallback(
                int code,
                IntPtr wParam,
                IntPtr lParam)
            {
                if (code == HCBT_ACTIVATE && !centered)
                {
                    StringBuilder className = new StringBuilder(256);
                    GetClassName(wParam, className, className.Capacity);

                    // 標準ダイアログだけを対象にする
                    if (className.ToString() == "#32770")
                    {
                        centered = true;
                        CenterWindow(wParam);
                    }
                }

                return CallNextHookEx(
                    hook, code, wParam, lParam);
            }

            private void CenterWindow(IntPtr hWnd)
            {
                if (!GetWindowRect(hWnd, out RECT rect))
                    return;

                int width = rect.Right - rect.Left;
                int height = rect.Bottom - rect.Top;

                int ownerWidth = ownerRect.Right - ownerRect.Left;
                int ownerHeight = ownerRect.Bottom - ownerRect.Top;

                int x = ownerRect.Left + (ownerWidth - width) / 2;
                int y = ownerRect.Top + (ownerHeight - height) / 2;

                // 画面の表示可能領域からはみ出さないようにする
                x = Math.Max(
                    workingArea.Left,
                    Math.Min(x, workingArea.Right - width));

                y = Math.Max(
                    workingArea.Top,
                    Math.Min(y, workingArea.Bottom - height));

                SetWindowPos(
                    hWnd,
                    IntPtr.Zero,
                    x,
                    y,
                    0,
                    0,
                    SWP_NOSIZE | SWP_NOZORDER | SWP_NOACTIVATE);
            }

            public void Dispose()
            {
                if (hook != IntPtr.Zero)
                {
                    UnhookWindowsHookEx(hook);
                    hook = IntPtr.Zero;
                }

                GC.KeepAlive(hookProc);
            }
        }

        // 親ウィンドウを明示的に指定する
        public static DialogResult Show(
            IWin32Window owner,
            string text,
            string caption = "",
            MessageBoxButtons buttons = MessageBoxButtons.OK,
            MessageBoxIcon icon = MessageBoxIcon.None)
        {
            if (owner == null)
                return MessageBox.Show(text, caption, buttons, icon);

            using (new CenterHook(owner))
            {
                return MessageBox.Show(
                    owner,
                    text,
                    caption,
                    buttons,
                    icon);
            }
        }

        // 親ウィンドウを省略する
        public static DialogResult Show(
            string text,
            string caption = "",
            MessageBoxButtons buttons = MessageBoxButtons.OK,
            MessageBoxIcon icon = MessageBoxIcon.None)
        {
            Form? owner = Form.ActiveForm;

            if (owner == null)
                return MessageBox.Show(text, caption, buttons, icon);

            return Show(owner, text, caption, buttons, icon);
        }
    }
}