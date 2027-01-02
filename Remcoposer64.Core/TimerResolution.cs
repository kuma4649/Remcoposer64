using System.Runtime.InteropServices;

namespace Remcoposer64.Core
{
    /// <summary>
    /// 送信を待つ Thread.Sleep(1) が長くならないように、タイマーの精度を 1ms にする
    /// </summary>
    internal static class TimerResolution
    {
        [DllImport("winmm.dll")]
        private static extern uint timeBeginPeriod(uint period);

        private static bool enabled = false;

        public static void Enable()
        {
            if (enabled) return;
            enabled = true;
            timeBeginPeriod(1);
        }
    }
}
