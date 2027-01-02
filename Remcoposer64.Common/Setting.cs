using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using static Remcoposer64.Common.Setting;

namespace Remcoposer64.Common
{
    public class Setting
    {

        public Log log = new Log();
        public Player player = new Player();
        public StepEditor stepEditor = new StepEditor();
        public MidiOut midiOut { get; set; } = new();
        public MidiIn midiIn { get; set; } = new();
        public OutputDevice outputDevice { get; set; } = new();
        public ShortCutKey shortcut { get; set; } = new();
        public SysExFolder SysEx { get; set; } = new();
        public UI ui { get; set; } = new();
        public Setting.Common common { get; set; } = new();

        public Setting()
        {
#if DEBUG
            Assembly asm = Assembly.GetExecutingAssembly();
            foreach (string s in asm.GetManifestResourceNames())
            {
                Debug.WriteLine(s);
            }

            Debug.WriteLine(Assembly.GetExecutingAssembly().FullName);
            Debug.WriteLine(Assembly.GetCallingAssembly().FullName);

            asm = typeof(ShortCutKey).Assembly;

            foreach (string s in asm.GetManifestResourceNames())
            {
                Debug.WriteLine(s);
            }
#endif
        }

        public Setting Copy()
        {
            Setting setting = new Setting();
            setting.log = this.log.Copy();
            setting.player = this.player.Copy();
            setting.stepEditor = this.stepEditor.Copy();
            setting.midiOut = this.midiOut.Copy();
            setting.midiIn = this.midiIn.Copy();
            setting.outputDevice = this.outputDevice.Copy();
            setting.shortcut = this.shortcut.Copy();
            setting.ui = this.ui.Copy();
            setting.common = this.common.Copy();
            setting.SysEx = this.SysEx.DeepClone();

            return setting;
        }

        public void Save()
        {
            try
            {
                string fullPath = Remcoposer64.Common.Common.settingFilePath;
                fullPath = Path.Combine(fullPath, Remcoposer64.Common.Common.cntSettingFileName);

                XmlSerializer serializer = new(typeof(Setting), typeof(Setting).GetNestedTypes());
                using StreamWriter sw = new(fullPath, false, new UTF8Encoding(false));
                serializer.Serialize(sw, this);
            }
            catch (Exception ex)
            {
                Remcoposer64.Common.Log.ForcedWrite(ex);
            }
        }

        public static Setting Load()
        {
            try
            {
                string fullPath = Remcoposer64.Common.Common.settingFilePath;
                fullPath = Path.Combine(fullPath, Remcoposer64.Common.Common.cntSettingFileName);

                Setting sett;
                if (!File.Exists(fullPath))
                {
                    sett= new Setting();
                }
                else
                {
                    XmlSerializer serializer = new(typeof(Setting), typeof(Setting).GetNestedTypes());
                    using StreamReader sr = new(fullPath, new UTF8Encoding(false));

                    sett = (Setting)serializer.Deserialize(sr);
                }

                if (sett != null && 
                    (sett.shortcut == null 
                    || sett.shortcut.Info == null 
                    || sett.shortcut.Info.Length < 1))
                {
                    sett.shortcut = new();
                    sett.shortcut.LoadDefault();
                }
                else if (sett != null && sett.shortcut != null && sett.shortcut.Info != null)
                {
                    ShortCutKey sck = new();
                    sck.LoadDefault();
                    sett.shortcut.Info = sett.shortcut.MergeDefaultShortcut(
                        sck.Info,
                        sett.shortcut.Info,
                        sett.shortcut.RemovedFunctions);
                }

                return sett;
            }
            catch (Exception ex)
            {
                Remcoposer64.Common.Log.ForcedWrite(ex);
                Setting sett = new Setting();
                sett.shortcut = new();
                sett.shortcut.LoadDefault();
                return sett;
            }
        }



        [Serializable]
        public class Log
        {
            public int MAXLogLine { get; set; } = 5000;
            public int SkipCount { get; set; } = 1000;

            public Log Copy()
            {
                Log log = new Log();
                log.MAXLogLine = this.MAXLogLine;
                log.SkipCount = this.SkipCount;
                return log;
            }
        }

        [Serializable]
        public class Player
        {
            public bool RCPMuteMode { get; set; } = true;
            public double playSpeed { get; set; } = 1.0;
            public int SkipModeType { get; set; } = 0;
            public bool QuickMeasure { get; set; } = true;

            public Player Copy()
            {
                Player player = new Player();
                player.RCPMuteMode = this.RCPMuteMode;
                player.playSpeed = this.playSpeed;
                player.SkipModeType = this.SkipModeType;
                player.QuickMeasure = this.QuickMeasure;
                return player;
            }
        }

        [Serializable]
        public class StepEditor
        {
            public bool NotePreview { get; set; } = true;
            public int NotePreviewST { get; set; } = 48;
            public int NotePreviewGT { get; set; } = 48;
            public int NotePreviewVel { get; set; } = 110;

            public StepEditor Copy()
            {
                StepEditor stepEditor = new StepEditor();
                stepEditor.NotePreview = this.NotePreview;
                stepEditor.NotePreviewST = this.NotePreviewST;
                stepEditor.NotePreviewGT = this.NotePreviewGT;
                stepEditor.NotePreviewVel = this.NotePreviewVel;
                return stepEditor;
            }
        }

        [Serializable]
        public class MidiOut
        {
            public string GMReset { get; set; } = "F0,7E,7F,09,01,F7";
            public string XGReset { get; set; } = "F0,43,10,4C,00,00,7E,00,F7";
            public string GSReset { get; set; } = "F0,41,10,42,12,40,00,7F,00,41,F7";
            public string Custom { get; set; } = "";
            public int CurrentDev { get; set; } = 0;

            public List<midiOutInfo[]> lstMidiOutInfo { get; set; } = null;

            public MidiOut Copy()
            {
                MidiOut MidiOut = new MidiOut();

                MidiOut.GMReset = this.GMReset;
                MidiOut.XGReset = this.XGReset;
                MidiOut.GSReset = this.GSReset;
                MidiOut.Custom = this.Custom;
                MidiOut.CurrentDev = this.CurrentDev;
                MidiOut.lstMidiOutInfo = null;
                if (this.lstMidiOutInfo != null && this.lstMidiOutInfo.Count>0)
                {
                    MidiOut.lstMidiOutInfo = new List<midiOutInfo[]>();
                    foreach (var item in this.lstMidiOutInfo)
                    {
                        if (item == null) continue;

                        midiOutInfo[] newItem = new midiOutInfo[item.Length];
                        for (int i = 0; i < item.Length; i++)
                        {
                            newItem[i] = item[i].Copy();
                        }
                        MidiOut.lstMidiOutInfo.Add(newItem);
                    }
                }

                return MidiOut;
            }

        }

        [Serializable]
        public class midiOutInfo
        {

            public int id = 0;
            public int manufacturer = -1;
            public string name = "";
            public string alias = "";
            public int type = 0;//GM / XG / GS / LA / GS(SC - 55_1) / GS(SC - 55_2)

            public int beforeSendType = 0;//None / GM Reset / XG Reset / GS Reset / Custom
            public bool isVST = false;
            public string fileName = "";
            public string vendor = "";
            public int latency = 0;//この音源が遅れて鳴る時間 (ms)

            public midiOutInfo Copy()
            {
                midiOutInfo moi = new midiOutInfo();
                moi.id = this.id;
                moi.manufacturer = this.manufacturer;
                moi.name = this.name;
                moi.alias = this.alias;
                moi.type = this.type;
                moi.beforeSendType = this.beforeSendType;
                moi.isVST = this.isVST;
                moi.fileName = this.fileName;
                moi.vendor = this.vendor;
                moi.latency = this.latency;
                return moi;
            }
        }

        [Serializable]
        public class MidiIn
        {
            public List<midiInInfo[]> lstMidiInInfo { get; set; } = null;
            public int CurrentDev { get; set; } = 0;

            public MidiIn Copy()
            {
                MidiIn MidiIn = new MidiIn();

                MidiIn.CurrentDev = this.CurrentDev;
                MidiIn.lstMidiInInfo = null;
                if (this.lstMidiInInfo != null)
                {
                    MidiIn.lstMidiInInfo = new List<midiInInfo[]>();
                    foreach (var item in this.lstMidiInInfo)
                    {
                        if (item == null) continue;

                        midiInInfo[] newItem = new midiInInfo[item.Length];
                        for (int i = 0; i < item.Length; i++)
                        {
                            newItem[i] = item[i].Copy();
                        }
                        MidiIn.lstMidiInInfo.Add(newItem);
                    }
                }

                return MidiIn;
            }

        }

        [Serializable]
        public class midiInInfo
        {

            public int id = 0;
            public int manufacturer = -1;
            public string name = "";
            public string alias = "";
            public int type = 0;//GM / XG / GS / LA / GS(SC - 55_1) / GS(SC - 55_2)

            public int beforeSendType = 0;//None / GM Reset / XG Reset / GS Reset / Custom
            public bool isVST = false;
            public string fileName = "";
            public string vendor = "";

            public midiInInfo Copy()
            {
                midiInInfo mii = new midiInInfo();
                mii.id = this.id;
                mii.manufacturer = this.manufacturer;
                mii.name = this.name;
                mii.alias = this.alias;
                mii.type = this.type;
                mii.beforeSendType = this.beforeSendType;
                mii.isVST = this.isVST;
                mii.fileName = this.fileName;
                mii.vendor = this.vendor;
                return mii;
            }
        }


        /// <summary>
        /// 音声出力の設定 (MDPlayer の Setting.OutputDevice を移植)
        /// </summary>
        [Serializable]
        public class OutputDevice
        {
            public const int DEV_WaveOut = 0;
            public const int DEV_DirectSound = 1;
            public const int DEV_Wasapi = 2;
            public const int DEV_Asio = 3;

            public int DeviceType { get; set; } = DEV_Wasapi;
            public int Latency { get; set; } = 50;
            public string WaveOutDeviceName { get; set; } = "";
            public string DirectSoundDeviceName { get; set; } = "";
            public string WasapiDeviceName { get; set; } = "";
            public bool WasapiShareMode { get; set; } = true;
            public string AsioDeviceName { get; set; } = "";
            public int SampleRate { get; set; } = 48000;

            public OutputDevice Copy() => (OutputDevice)MemberwiseClone();
        }

        [Serializable]
        public class UI
        {
            public List<string> OpenFiles { get; set; } = [];
            public formStatus FormMain { get; set; } = new formStatus();
            public formStatus FormOpePanel { get; set; } = new formStatus();
            public formStatus FormLogViewer { get; set; } = new formStatus();
            public formStatus FormInformation { get; set; } = new formStatus();
            public List<string> RecentFiles { get; set; } = new();
            public int RecentFilesMaxCount { get; set; } = 10;

            public UI Copy()
            {
                UI ui = new();
                ui.OpenFiles = this.OpenFiles;
                ui.FormMain = this.FormMain.Copy();
                ui.FormOpePanel = this.FormOpePanel.Copy();
                ui.FormLogViewer = this.FormLogViewer.Copy();
                ui.FormInformation = this.FormInformation.Copy();
                ui.RecentFiles = this.RecentFiles;
                ui.RecentFilesMaxCount = this.RecentFilesMaxCount;

                return ui;
            }
        }

        [Serializable]
        public class Common
        {
            public GraphType GraphType { get; set; } = GraphType.Vortice;
            public int FontSize { get; set; } = 16;
            public int TrackEditorRow { get; set; } = 2;
            public EditorFontSize StepEditorFontSize { get; set; } = EditorFontSize.Large16;

            public Common Copy()
            {
                Common cmn = new Common();
                cmn.GraphType = this.GraphType;
                cmn.FontSize = this.FontSize;
                cmn.StepEditorFontSize = this.StepEditorFontSize;
                cmn.TrackEditorRow = this.TrackEditorRow;

                return cmn;
            }
        }

        public enum GraphType
        {
            GDI,Vortice
        }

        public class formStatus
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int Width { get; set; }
            public int Height { get; set; }
            public FormWindowState State { get; set; }
            public string ScreenDeviceName { get; set; } = "";
            public bool Visible { get; set; }

            public formStatus Copy()
            {
                formStatus fs = new();
                fs.X = this.X;
                fs.Y = this.Y;
                fs.Width = this.Width;
                fs.Height = this.Height;
                fs.State = this.State;
                fs.ScreenDeviceName = this.ScreenDeviceName;
                fs.Visible = this.Visible;
                return fs;
            }
        }

    }
}
