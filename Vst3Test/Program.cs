namespace Vst3Test
{
    internal static class Program
    {
        // VSTi はスレッドを STA にしておく必要がある
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
