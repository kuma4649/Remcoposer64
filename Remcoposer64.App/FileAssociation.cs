using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace Remcoposer64.App
{
    /// <summary>
    /// 拡張子の関連付け。管理者権限が要らないように、現在のユーザーだけに登録する
    /// </summary>
    internal static class FileAssociation
    {
        private const string ProgId = "Remcoposer64.rmc";

        [DllImport("shell32.dll")]
        private static extern void SHChangeNotify(int eventId, uint flags, IntPtr item1, IntPtr item2);

        public static void RegisterRmc()
        {
            string exePath = Application.ExecutablePath;
            string iconPath = Path.Combine(AppContext.BaseDirectory, "RemcoposerFile.ico");

            using (var ext = Registry.CurrentUser.CreateSubKey(@"Software\Classes\.rmc"))
                ext.SetValue("", ProgId);

            using (var prog = Registry.CurrentUser.CreateSubKey(@"Software\Classes\" + ProgId))
            {
                prog.SetValue("", "Remcoposer64 Song");
                using (var icon = prog.CreateSubKey("DefaultIcon"))
                    icon.SetValue("", $"\"{iconPath}\"");
                using (var command = prog.CreateSubKey(@"shell\open\command"))
                    command.SetValue("", $"\"{exePath}\" \"%1\"");
            }

            // エクスプローラーに関連付けの変更を知らせる (SHCNE_ASSOCCHANGED)
            SHChangeNotify(0x08000000, 0, IntPtr.Zero, IntPtr.Zero);
        }
    }
}
