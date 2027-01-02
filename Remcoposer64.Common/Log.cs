using System;
using System.Collections.Generic;
using System.Resources;
using System.Text;

namespace Remcoposer64.Common
{
    public static class Log
    {
#if DEBUG
        public static bool debug = true;
        public static LogLevel logLevel = LogLevel.Trace;
#else
        public static bool debug = false;
        public static LogLevel logLevel = LogLevel.Information;
#endif
        private static object logLock = new object();
        public static bool consoleEchoBack = false;
        private static Encoding sjisEnc;
        public static string path = "";
        public static Action<string> logger = null;

        static Log()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            sjisEnc = Encoding.GetEncoding("Shift_JIS");
        }

        // ログは設定ファイルと同じフォルダに出力する。
        // カレントディレクトリに左右されないように、毎回フルパスを組み立てる
        private static void CheckPath()
        {
            string dir = Common.settingFilePath;
            if (string.IsNullOrEmpty(dir)) dir = Common.GetApplicationDataFolder(true);
            string fullPath = Path.GetFullPath(Path.Combine(dir, Common.cntLogFilename));
            if (fullPath == path) return;

            // 出力先が決まったら、前回のログを消して書き始める
            if (File.Exists(fullPath)) File.Delete(fullPath);
            path = fullPath;
        }

        private static void logging(LogLevel logLvl, string msg, params object[] prm)
        {
            if (logLvl != LogLevel.Enforcement && !debug && logLevel > logLvl) return;

            lock (logLock)
            {
                string timefmt = DateTime.Now.ToString(Common.cntTimeFormat).Trim();
                string mmsg;
                if (prm != null && prm.Length > 0) mmsg = string.Format(msg, prm);
                else mmsg = msg;
                string tmsg = string.Format("[{0}][{1}]{2}", timefmt, logLvl, mmsg);
                logger?.Invoke(tmsg);
                if (consoleEchoBack) Console.WriteLine(tmsg);
                using (StreamWriter writer = new StreamWriter(path, true, sjisEnc))
                {
                    writer.WriteLine(tmsg);
                    //writer.WriteLine(mmsg);
                }
            }
        }

        public static void ForcedWrite(string msg, params object[] prm)
        {
            try
            {
                CheckPath();
                logging(LogLevel.Enforcement, msg, prm);
            }
            catch
            {
            }
        }

        public static void ForcedWrite(Exception e)
        {
            try
            {
                CheckPath();
                string msg = string.Format(Common.cntExceptionFormat, e.GetType().Name, e.Message, e.Source, e.StackTrace);
                Exception ie = e;
                while (ie.InnerException != null)
                {
                    ie = ie.InnerException;
                    msg += string.Format(Common.cntInnerExceptionFormat, ie.GetType().Name, ie.Message, ie.Source, ie.StackTrace);
                }
                logging(LogLevel.Enforcement, msg);
            }
            catch
            {
            }
        }

        public static void Write(string msg, params object[] prm)
        {
            try
            {
                CheckPath();
                logging(LogLevel.Information, msg, prm);
            }
            catch
            {
            }
        }

        public static void Write(LogLevel logLevel, string msg, params object[] prm)
        {
            try
            {
                CheckPath();
                logging(logLevel, msg, prm);
            }
            catch
            {
            }
        }

        public static void SetLogger(Action<string> logger)
        {
            lock (logLock)
            {
                Log.logger = logger;
            }
        }
    }
}
