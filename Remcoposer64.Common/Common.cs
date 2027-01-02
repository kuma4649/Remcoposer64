using System.Text;
using WeifenLuo.WinFormsUI.Docking;

namespace Remcoposer64.Common
{
    public static class Common
    {
        public static readonly string AssemblyTitle = "Remcoposer64";
        public static readonly string cntSettingFileName = "Setting.xml";
        public static readonly string cntLayoutFileName = "layout.xml";
        public static readonly string cntLogFilename = "log.txt";
        public static readonly string cntTimeFormat="yyMMddHHmmssfff";
        public static readonly string cntExceptionFormat= "Exception:\r\n- Type ------\r\n{0}\r\n- Message ------\r\n{1}\r\n- Source ------\r\n{2}\r\n- StackTrace ------\r\n{3}\r\n";
        public static readonly string cntInnerExceptionFormat= "InnerException:\r\n- Type ------\r\n{0}\r\n- Message ------\r\n{1}\r\n- Source ------\r\n{2}\r\n- StackTrace ------\r\n{3}\r\n";
        public static readonly string cntNoTitle="No title";
        public static readonly string cntSMF0DefaultTrackName= "Channel {0}";
        public static readonly string cntNullDevice= "Null Device";
        public static readonly string cntSMF0DefaultPartName= "Channel {0} Part";
        public static readonly string cntSMF1ConductorTrackName= "Conductor track";
        public static readonly string cntSMF1DefaultTrackName = "Track {0}";
        public static readonly string cntSMF1DefaultPartName = "Track {0} Part";

        // 設定ファイルを置くディレクトリパス
        public static string settingFilePath = "";

        public static int DATA_SEQUENCE_FREQUENCE { get; set; } = 44100;

        public static string GetApplicationDataFolder(bool make = false)
        {
            try
            {
                string appPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string fullPath;
                fullPath = System.IO.Path.Combine(appPath, "KumaApp", AssemblyTitle);
                if (!System.IO.Directory.Exists(fullPath)) System.IO.Directory.CreateDirectory(fullPath);

                return fullPath;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Resource フォルダなど、実行ファイルと一緒に置くファイルの絶対パスを返す
        /// </summary>
        public static string GetResourcePath(string relativePath)
            => Path.Combine(AppContext.BaseDirectory, relativePath);

        // ウィンドウに表示するアプリのアイコン (起動時に frmMain が設定する)
        public static System.Drawing.Icon AppIcon { get; set; }

        public static void SetExecutablePath(string executablePath)
        {
            try
            {
                string fn = Common.cntSettingFileName;
                if (File.Exists(Path.Combine(Path.GetDirectoryName(executablePath), fn)))
                {
                    //アプリケーションと同じフォルダに設定ファイルがあるならそちらを使用する
                    Common.settingFilePath = Path.GetDirectoryName(executablePath);
                }
                else
                {
                    //上記以外は、アプリケーション向けデータフォルダを使用する
                    Common.settingFilePath = Common.GetApplicationDataFolder(true);
                }
            }
            catch (Exception ex)
            {
                Log.ForcedWrite(ex);
                Common.settingFilePath = Common.GetApplicationDataFolder(true);
            }
        }

        /// <summary>
        /// 以下のサイトのメソッドを使用しています。ありがとうございます！
        ///from
        ///DOBON.NET
        ///URL : https://dobon.net/vb/dotnet/string/detectcode.html
        ///
        /// 文字コードを判別する
        /// </summary>
        /// <remarks>
        /// Jcode.pmのgetcodeメソッドを移植したものです。
        /// Jcode.pm(http://openlab.ring.gr.jp/Jcode/index-j.html)
        /// Jcode.pmの著作権情報
        /// Copyright 1999-2005 Dan Kogai <dankogai@dan.co.jp>
        /// This library is free software; you can redistribute it and/or modify it
        ///  under the same terms as Perl itself.
        /// </remarks>
        /// <param name="bytes">文字コードを調べるデータ</param>
        /// <returns>適当と思われるEncodingオブジェクト。
        /// 判断できなかった時はnull。</returns>
        public static System.Text.Encoding GetCode(byte[] bytes)
        {
            const byte bEscape = 0x1B;
            const byte bAt = 0x40;
            const byte bDollar = 0x24;
            const byte bAnd = 0x26;
            const byte bOpen = 0x28;    //'('
            const byte bB = 0x42;
            const byte bD = 0x44;
            const byte bJ = 0x4A;
            const byte bI = 0x49;

            int len = bytes.Length;
            byte b1, b2, b3, b4;

            //Encode::is_utf8 は無視

            bool isBinary = false;
            for (int i = 0; i < len; i++)
            {
                b1 = bytes[i];
                if (b1 <= 0x06 || b1 == 0x7F || b1 == 0xFF)
                {
                    //'binary'
                    //isBinary = true;
                    // SJIS の 2 バイト目としてありえない値だけをバイナリ扱いする
                    if (i != len - 1 && (b1 == 0x00 || b1 == 0xFF))
                    {
                        isBinary = true;
                    }
                    if (b1 == 0x00 && i < len - 1 && bytes[i + 1] <= 0x7F)
                    {
                        //smells like raw unicode
                        return System.Text.Encoding.Unicode;
                    }
                }
            }
            if (isBinary)
            {
                return null;
            }

            //not Japanese
            bool notJapanese = true;
            for (int i = 0; i < len; i++)
            {
                b1 = bytes[i];
                if (b1 == bEscape || 0x80 <= b1)
                {
                    notJapanese = false;
                    break;
                }
            }
            if (notJapanese)
            {
                return System.Text.Encoding.ASCII;
            }

            for (int i = 0; i < len - 2; i++)
            {
                b1 = bytes[i];
                b2 = bytes[i + 1];
                b3 = bytes[i + 2];

                if (b1 == bEscape)
                {
                    if (b2 == bDollar && b3 == bAt)
                    {
                        //JIS_0208 1978
                        //JIS
                        return System.Text.Encoding.GetEncoding(50220);
                    }
                    else if (b2 == bDollar && b3 == bB)
                    {
                        //JIS_0208 1983
                        //JIS
                        return System.Text.Encoding.GetEncoding(50220);
                    }
                    else if (b2 == bOpen && (b3 == bB || b3 == bJ))
                    {
                        //JIS_ASC
                        //JIS
                        return System.Text.Encoding.GetEncoding(50220);
                    }
                    else if (b2 == bOpen && b3 == bI)
                    {
                        //JIS_KANA
                        //JIS
                        return System.Text.Encoding.GetEncoding(50220);
                    }
                    if (i < len - 3)
                    {
                        b4 = bytes[i + 3];
                        if (b2 == bDollar && b3 == bOpen && b4 == bD)
                        {
                            //JIS_0212
                            //JIS
                            return System.Text.Encoding.GetEncoding(50220);
                        }
                        if (i < len - 5 &&
                            b2 == bAnd && b3 == bAt && b4 == bEscape &&
                            bytes[i + 4] == bDollar && bytes[i + 5] == bB)
                        {
                            //JIS_0208 1990
                            //JIS
                            return System.Text.Encoding.GetEncoding(50220);
                        }
                    }
                }
            }

            //should be euc|sjis|utf8
            //use of (?:) by Hiroki Ohzaki <ohzaki@iod.ricoh.co.jp>
            int sjis = 0;
            int euc = 0;
            int utf8 = 0;
            for (int i = 0; i < len - 1; i++)
            {
                b1 = bytes[i];
                b2 = bytes[i + 1];
                if (((0x81 <= b1 && b1 <= 0x9F) || (0xE0 <= b1 && b1 <= 0xFC)) &&
                    ((0x40 <= b2 && b2 <= 0x7E) || (0x80 <= b2 && b2 <= 0xFC)))
                {
                    //SJIS_C
                    sjis += 2;
                    i++;
                }
                else if(0xa1<=b1 && b1 <= 0xdf)
                {
                    sjis += 1;
                }
            }
            for (int i = 0; i < len - 1; i++)
            {
                b1 = bytes[i];
                b2 = bytes[i + 1];
                if (((0xA1 <= b1 && b1 <= 0xFE) && (0xA1 <= b2 && b2 <= 0xFE)) ||
                    (b1 == 0x8E && (0xA1 <= b2 && b2 <= 0xDF)))
                {
                    //EUC_C
                    //EUC_KANA
                    euc += 2;
                    i++;
                }
                else if (i < len - 2)
                {
                    b3 = bytes[i + 2];
                    if (b1 == 0x8F && (0xA1 <= b2 && b2 <= 0xFE) &&
                        (0xA1 <= b3 && b3 <= 0xFE))
                    {
                        //EUC_0212
                        euc += 3;
                        i += 2;
                    }
                }
            }
            for (int i = 0; i < len - 1; i++)
            {
                b1 = bytes[i];
                b2 = bytes[i + 1];
                if ((0xC0 <= b1 && b1 <= 0xDF) && (0x80 <= b2 && b2 <= 0xBF))
                {
                    //UTF8
                    utf8 += 2;
                    i++;
                }
                else if (i < len - 2)
                {
                    b3 = bytes[i + 2];
                    if ((0xE0 <= b1 && b1 <= 0xEF) && (0x80 <= b2 && b2 <= 0xBF) &&
                        (0x80 <= b3 && b3 <= 0xBF))
                    {
                        //UTF8
                        utf8 += 3;
                        i += 2;
                    }
                }
            }
            //M. Takahashi's suggestion
            //utf8 += utf8 / 2;

            System.Diagnostics.Debug.WriteLine(
                string.Format("sjis = {0}, euc = {1}, utf8 = {2}", sjis, euc, utf8));
            if (euc > sjis && euc > utf8)
            {
                //EUC
                return System.Text.Encoding.GetEncoding(51932);
            }
            else if (sjis > euc && sjis > utf8)
            {
                //SJIS
                return System.Text.Encoding.GetEncoding(932);
            }
            else if (utf8 > euc && utf8 > sjis)
            {
                //UTF8
                return System.Text.Encoding.UTF8;
            }

            return null;
        }

        public static Encoding GetCode(byte[] bs, int ptr, int v)
        {
            while (v > 0 && bs[ptr + v - 1] == 0x00) v--;

            byte[] dst = new byte[v];
            Array.Copy(bs, ptr, dst, 0, v);
            return GetCode(dst);
        }

        public static string GetDockPanelXml(DockPanel dp)
        {
            string xmlString = "";
            using (MemoryStream ms = new MemoryStream())
            {
                // 第1引数に MemoryStream、第2引数に文字コードを指定して保存
                dp.SaveAsXml(ms, Encoding.UTF8);

                // ストリームの先頭に戻して文字列に変換
                ms.Position = 0;
                using (StreamReader reader = new StreamReader(ms, Encoding.UTF8))
                {
                    xmlString = reader.ReadToEnd();
                }
            }

            return xmlString;
        }

        public static void WriteUInt16BE(BinaryWriter writer, ushort value)
        {
            writer.Write((byte)(value >> 8));
            writer.Write((byte)value);
        }

        public static void WriteUInt32BE(BinaryWriter writer, uint value)
        {
            writer.Write((byte)(value >> 24));
            writer.Write((byte)(value >> 16));
            writer.Write((byte)(value >> 8));
            writer.Write((byte)value);
        }

        /// <summary>
        /// SMF用の可変長数値（VLQ）を書き込む。
        /// </summary>
        /// <param name="writer">書き込み先</param>
        /// <param name="value">0 ～ 0x0FFFFFFF</param>
        public static void WriteVLQ(BinaryWriter writer, uint value)
        {
            if (value > 0x0FFFFFFF)
                throw new ArgumentOutOfRangeException(nameof(value));

            uint buffer = value & 0x7F;

            while ((value >>= 7) != 0)
            {
                buffer <<= 8;
                buffer |= (value & 0x7F) | 0x80;
            }

            while (true)
            {
                writer.Write((byte)buffer);

                if ((buffer & 0x80) == 0)
                    break;

                buffer >>= 8;
            }
        }

    }
}
