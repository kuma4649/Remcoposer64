using Remcoposer64.Common;
using Remcoposer64.SysExEditorPanel;

namespace Remcoposer64.Test
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://alias.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            UndoRedoManager.UndoRedoManager urmng = new UndoRedoManager.UndoRedoManager();

            SysExEditorForm frm = new SysExEditorForm();
            Setting setting = Setting.Load();
            frm.SetContext(setting, urmng);
            frm.SetData("test data",[0xf0, 1, 2, 3, 0x80, 0x81, 0x82, 0x83, 0x84, 0xf7]);

            Application.Run(frm);
        }
    }
}