using Remcoposer64.App.form;
using Remcoposer64.Common;
using Remcoposer64.Core;
using Remcoposer64.Core.Player;
using Remcoposer64.ProjectData;
using Remcoposer64.StepEditorPanel.EventArgs;
using Remcoposer64.StepEditorPanelControl.EventArgs;
using Remcoposer64.TrackEditor;
using System.Text;
using System.Text.Json.Schema;
using WeifenLuo.WinFormsUI.Docking;

namespace Remcoposer64.App
{
    public partial class frmMain : Form
    {
        public Setting setting;
        private UndoRedoManager.UndoRedoManager undoMng;
        private MeasureInfoManager measInfoMng;
        private MIDIProject currentProject = null;
        internal MIDIProject CurrentProject => currentProject;
        private RmPlayer player = null;

        private frmLogViewer logViewer;
        private frmOpePanel opePanel;
        private frmInformation info;
        private frmVstiPalette vstiPalette;
        private frmProject frmProject;
        private List<frmStepEditor> stepEditors = new List<frmStepEditor>();
        private readonly System.Windows.Forms.Timer statusTimer = new System.Windows.Forms.Timer();

        public frmMain()
        {
            Initial();
        }

        private string startupFile;

        public frmMain(string[] args)
        {
            // ファイルを指定して起動した場合 (関連付けからの起動) は、後でそのファイルを開く
            if (args.Length > 1 && File.Exists(args[1])) startupFile = args[1];

            Initial();
        }

        internal void Play()
        {
            if (currentProject == null)
            {
                Common.CenteredMessageBox.Show(this, "There are no projects to play.");
                return;
            }

            Stop();

            //player.InitialPlay();
            PrepareVsti();
            player.PlayMusic(currentProject);
        }

        internal void Stop(bool sendAllSoundOff = true)
        {
            player.StopPlayback(sendAllSoundOff);
        }

        internal void FileOpen()
        {
            var ofd = new OpenFileDialog();
            ofd.Filter = "All support files (*.rmc;*.mid;*.rcp;*.g36)|*.rmc;*.mid;*.rcp;*.g36|RMC Files (*.rmc)|*.rmc|MIDI Files (*.mid)|*.mid|RCP Files (*.rcp;*.g36)|*.rcp;*.g36";
            //ofd.Filter = "RMC Files (*.rmc)|*.rmc";

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            if (Path.GetExtension(ofd.FileName).ToLower() != ".rmc")
            {
                ImportMidiFile(ofd.FileName);
                undoMng.Clear();
                AddRecentFile(ofd.FileName);
                UpdateRecentFiles();
                return;
            }

            // プロジェクトをロード
            MIDIProject prj = MIDIProject.Load(ofd.FileName);
            if (prj == null)
            {
                Common.CenteredMessageBox.Show(this, "Failed to load the project.",
                                "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CloseProject();
            undoMng.Clear();
            AddRecentFile(ofd.FileName);
            UpdateRecentFiles();

            // プロジェクトの UI を構築
            AddProjectTab(prj, true);
            UpdateTitle();
            UpdateInformation(prj);

            // ファイル名を更新
            prj.Information.FileFullName = ofd.FileName;
            prj.Information.FileName = Path.GetFileNameWithoutExtension(ofd.FileName);
        }

        internal bool FileSave()
        {
            try
            {
                vstiPalette?.CommitEdit();
                CaptureVstiStates();
                MIDIProject prj = currentProject;
                string fn = prj.Information.FileFullName;
                if (string.IsNullOrEmpty(fn))
                {
                    fn = $"NewSequence_{DateTime.Now:yyMMddHHmmss}";
                }
                else
                    fn = Path.Combine(fn.Replace(Path.GetFileName(fn), ""), Path.GetFileNameWithoutExtension(fn));

                var sfd = new SaveFileDialog();
                sfd.FileName = fn;
                sfd.Filter = "RMC Files (*.rmc)|*.rmc";
                if (sfd.ShowDialog() != DialogResult.OK)
                    return false;

                prj.Information.FileFullName = sfd.FileName;
                prj.Information.FileName = Path.GetFileNameWithoutExtension(sfd.FileName);

                prj.Save(sfd.FileName);
                prj.VstiPaletteModified = false;

                ((frmProject)currentProject.parentForm).Text = prj.Information.FileName;
                undoMng.Clear();

                AddRecentFile(sfd.FileName);
                UpdateRecentFiles();
            }
            catch (Exception ex)
            {
                Common.CenteredMessageBox.Show(this, $"Failed to save the project.\r\n{ex.Message}",
                                "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        // 曲データに未保存の変更があるか (VSTi パレットは Undo の対象外なので別に調べる)
        private bool HasUnsavedChanges()
            => undoMng.GetUndoCount() || (currentProject?.VstiPaletteModified ?? false);

        internal string GetLocationText()
        {
            if (player == null) return "----:---:---";

            int meas = player.GetMeas() + 1;
            int step = player.GetStep() + 1;
            int tick = player.GetTick();

            if (meas <= 1 && step <= 1 && tick <= 0)
                return "----:---:---";

            return $"{meas:D4}:{step:D3}:{tick:D3}";
        }

        internal string GetTempoText()
        {
            if (player == null) return "---/---";
            int tempo = player.GetTempo();
            int bTempo = player.GetBaseTempo();
            if (tempo <= 0 || bTempo <= 0) return "---/---";
            return $"{tempo:D3}/{bTempo:D3}";
        }

        internal string GetTimeText()
        {
            if (player == null) return "-";

            long totalMs = player.GetTimeMSec();
            if (totalMs < 0) return "-";

            int h = (int)(totalMs / (1000 * 60 * 60));
            int m = (int)((totalMs / (1000 * 60)) % 60);
            int s = (int)((totalMs / 1000) % 60);
            int ms = (int)(totalMs % 1000);

            return $"{h:D3}:{m:D2}:{s:D2}.{ms:D3}";
        }

        internal string GetBeatText()
        {
            if (player == null) return "---/---";
            int den = player.GetBeatDen();
            int mol = player.GetBeatMol();
            if (den <= 0 || mol <= 0) return "---/---";
            return $"{mol:D3}/{den:D3}";
        }


        //
        // Event
        //

        private void tsmiNewSequence_Click(object sender, EventArgs e)
        {
            // 新規作成時に保存されていない変更がある場合は確認する
            vstiPalette?.CommitEdit();
            CaptureVstiStates();
            if (HasUnsavedChanges())
            {
                DialogResult result = Common.CenteredMessageBox.Show(
                    this,
                    "There are unsaved changes. \r\nWould you like to save them before creating a new one?",
                    "Confirmation",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Cancel) return;
                else if (result == DialogResult.Yes)
                {
                    bool saveResult = FileSave();
                    if (!saveResult) return;
                }
            }

            CloseProject();
            undoMng.Clear();
            MIDIProject prj = new MIDIProject();
            // プロジェクトの UI を構築
            AddProjectTab(prj, true);
            UpdateTitle();
            UpdateInformation(prj);

            // ファイル名を更新
            prj.Information.FileFullName = "";
            prj.Information.FileName = "New Sequence";

        }

        private void tsmiOpenSequenceFile_Click(object sender, EventArgs e)
        {
            // ファイルを開く時に保存されていない変更がある場合は確認する
            vstiPalette?.CommitEdit();
            CaptureVstiStates();
            if (HasUnsavedChanges())
            {
                DialogResult result = Common.CenteredMessageBox.Show(
                    this,
                    "There are unsaved changes. \r\nDo you want to save them before opening the file?",
                    "Confirmation",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Cancel) return;
                else if (result == DialogResult.Yes)
                {
                    bool saveResult = FileSave();
                    if (!saveResult) return;
                }
            }

            FileOpen();

        }

        private void tsmiExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tsmiSetting_Click(object sender, EventArgs e)
        {
            frmSetting frm = new frmSetting(setting);
            DialogResult res = frm.ShowDialog();
            if (res != DialogResult.OK) return;

            setting = frm.GetSetting();
            setting.Save();

            // 出力の設定が変わるので、VSTi は一度解放する (次に使うときに読み込み直す)
            CaptureVstiStates();
            UnloadAllVsti();

            SetDevice();
            undoMng.Clear();
        }

        private void tsmiExportMid0_Click(object sender, EventArgs e)
        {
            ExportMidiFile(0);
        }

        private void tsmiExportMid1_Click(object sender, EventArgs e)
        {
            ExportMidiFile(1);
        }

        private void tsmiExportRcp_Click(object sender, EventArgs e)
        {
            ExportMidiFile(2);
        }

        private void tsmiExportG36_Click(object sender, EventArgs e)
        {
            ExportMidiFile(3);
        }

        private void tsmiImport_Click(object sender, EventArgs e)
        {
            // インポート時に保存されていない変更がある場合は確認する
            vstiPalette?.CommitEdit();
            CaptureVstiStates();
            if (HasUnsavedChanges())
            {
                DialogResult result = Common.CenteredMessageBox.Show(
                    this,
                    "There are unsaved changes. \r\nDo you want to save them before importing?",
                    "Confirmation",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Cancel) return;
                else if (result == DialogResult.Yes)
                {
                    bool saveResult = FileSave();
                    if (!saveResult) return;
                }
            }

            ImportMidiFile();
            undoMng.Clear();
        }


        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 終了時に保存されていない変更がある場合は確認する
            vstiPalette?.CommitEdit();
            CaptureVstiStates();
            if (HasUnsavedChanges())
            {
                DialogResult result = Common.CenteredMessageBox.Show(
                    this,
                    "There are unsaved changes. \r\nDo you want to save and exit?",
                    "Confirmation",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
                else if (result == DialogResult.Yes)
                {
                    bool saveResult = FileSave();
                    if (!saveResult)
                    {
                        e.Cancel = true;
                        return;
                    }
                }
            }

            try
            {
                UnloadAllVsti();

                // 演奏停止し、発音を消音し、更にMIDIデバイスをクローズする
                player.Close();

                try
                {
                    string fullPath = Common.Common.settingFilePath;
                    fullPath = Path.Combine(fullPath, Common.Common.cntLayoutFileName);
                    dockPanel1.SaveAsXml(fullPath);
                }
                catch { }

                SaveFormStatus();

                base.OnFormClosing(e);

                // 開いていたファイルを全て記憶する
                setting.ui.OpenFiles = new List<string>();
                if (currentProject != null && !string.IsNullOrWhiteSpace(currentProject.Information.FileFullName))// frmProject?.Tag is MIDIProject prj &&
                    setting.ui.OpenFiles.Add(currentProject.Information.FileFullName);

                setting.Save();
            }
            catch (Exception ex)
            {
                Common.CenteredMessageBox.Show(this, $"The cleanup process failed.\r\n{ex.Message}",
                                "Exit Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                e.Cancel = true;
                return;
            }
        }

        private void tsmiSaveSequenceFile_Click(object sender, EventArgs e)
        {
            FileSave();
        }


        private void tsmiOpenOpePanel_Click(object sender, EventArgs e)
        {
            if (opePanel != null)
            {
                opePanel.Close();
            }
            opePanel = new frmOpePanel(this);
            opePanel.afterClose = () =>
            {
                opePanel = null;
            };

            opePanel.Show(dockPanel1, new Rectangle(0, 0, 372, 121));
            //opePanel.Show();
            //opePanel.BringToFront();
        }

        private void tsmiOpenInformation_Click(object sender, EventArgs e)
        {
            if (info != null)
            {
                info.Close();
            }

            info = new frmInformation(currentProject);
            info.afterClose = () =>
            {
                info = null;
            };

            info.Show(dockPanel1, new Rectangle(0, 0, 640, 480));
            info.Size = new Size(640, 480);
        }

        // メニューから開くときと、起動時にレイアウトを復元するときの両方で使う
        private frmVstiPalette CreateVstiPalette()
        {
            var palette = new frmVstiPalette();
            palette.afterClose = () =>
            {
                vstiPalette = null;
            };
            palette.paletteChanged = () =>
            {
                UpdateTitle();
                frmProject?.Refresh(); // トラックの出力先の表示を更新する
                player?.UpdateLatency();
            };
            palette.openEditor = OpenVstiEditor;
            palette.itemRemoved = UnloadVsti;
            palette.autoLatency = item => vstiEngine.GetAutoLatency(item.Id);
            palette.SetProject(currentProject);

            return palette;
        }

        private void tsmiOpenVstiPalette_Click(object sender, EventArgs e)
        {
            if (vstiPalette != null)
            {
                vstiPalette.Close();
            }

            vstiPalette = CreateVstiPalette();

            vstiPalette.Show(dockPanel1, new Rectangle(0, 0, 710, 260));
        }

        private void tsmiOpenLogViewer_Click(object sender, EventArgs e)
        {
            if (logViewer != null)
            {
                logViewer.Close();
            }

            logViewer = new frmLogViewer(setting);
            logViewer.afterClose = () =>
            {
                logViewer = null;
            };

            logViewer.Show(dockPanel1, new Rectangle(0, 0, 640, 480));
            logViewer.Size = new Size(640, 480);

            //logViewer.Show();
            //logViewer.BringToFront();
        }

        internal void tsmiPlay_Click(object sender, EventArgs e)
        {
            Play();
        }

        private void tsmiStop_Click(object sender, EventArgs e)
        {
            Stop();
        }

        private void tsbMIDIOut_A_Click(object sender, EventArgs e)
        {
            ClearInputMode();
            SelectPresetButton(toolStrip1.Items, tsbMIDIOut_A);
            setting.midiOut.CurrentDev = 0;
            SetDevice();
        }

        private void tsbMIDIOut_B_Click(object sender, EventArgs e)
        {
            ClearInputMode();
            SelectPresetButton(toolStrip1.Items, tsbMIDIOut_B);
            setting.midiOut.CurrentDev = 1;
            SetDevice();
        }

        private void tsbMIDIOut_C_Click(object sender, EventArgs e)
        {
            ClearInputMode();
            SelectPresetButton(toolStrip1.Items, tsbMIDIOut_C);
            setting.midiOut.CurrentDev = 2;
            SetDevice();
        }

        private void tsbMIDIOut_D_Click(object sender, EventArgs e)
        {
            ClearInputMode();
            SelectPresetButton(toolStrip1.Items, tsbMIDIOut_D);
            setting.midiOut.CurrentDev = 3;
            SetDevice();
        }

        private void tsbMIDIOut_E_Click(object sender, EventArgs e)
        {
            ClearInputMode();
            SelectPresetButton(toolStrip1.Items, tsbMIDIOut_E);
            setting.midiOut.CurrentDev = 4;
            SetDevice();
        }

        private void tsbMIDIOut_F_Click(object sender, EventArgs e)
        {
            ClearInputMode();
            SelectPresetButton(toolStrip1.Items, tsbMIDIOut_F);
            setting.midiOut.CurrentDev = 5;
            SetDevice();
        }

        private void tsbMIDIOut_G_Click(object sender, EventArgs e)
        {
            ClearInputMode();
            SelectPresetButton(toolStrip1.Items, tsbMIDIOut_G);
            setting.midiOut.CurrentDev = 6;
            SetDevice();
        }


        private void tsbTrackRow1_Click(object sender, EventArgs e)
        {
            SelectPresetButton(toolStrip2.Items, tsbTrackRow1);
            setting.common.TrackEditorRow = 1;
            SetTrackEditorRow();
            ClearInputMode();
        }

        private void ClearInputMode()
        {
            foreach (var cnt in dockPanel1.Contents)
            {
                if (cnt is frmProject
                    && ((frmProject)cnt).Tag == currentProject
                    )
                {
                    foreach (var cnt2 in ((frmProject)cnt).Controls)
                    {
                        if (cnt2 is TrackEditorControl)
                        {
                            ((TrackEditorControl)cnt2).ClearInputMode();
                        }
                    }
                }
            }
        }

        private void tsbTrackRow2_Click(object sender, EventArgs e)
        {
            SelectPresetButton(toolStrip2.Items, tsbTrackRow2);
            setting.common.TrackEditorRow = 2;
            SetTrackEditorRow();
            ClearInputMode();

        }

        private void tsbTrackRow3_Click(object sender, EventArgs e)
        {
            SelectPresetButton(toolStrip2.Items, tsbTrackRow3);
            setting.common.TrackEditorRow = 3;
            SetTrackEditorRow();
            ClearInputMode();

        }


        private void tsbSEFont8_Click(object sender, EventArgs e)
        {
            SelectPresetButton(toolStrip3.Items, tsbSEFont8);
            setting.common.StepEditorFontSize = EditorFontSize.Small8;
            SetStepEditor();
            ClearInputMode();
        }

        private void tsbSEFont12_Click(object sender, EventArgs e)
        {
            SelectPresetButton(toolStrip3.Items, tsbSEFont12);
            setting.common.StepEditorFontSize = EditorFontSize.Medium12;
            SetStepEditor();
            ClearInputMode();

        }

        private void tsbSEFont16_Click(object sender, EventArgs e)
        {
            SelectPresetButton(toolStrip3.Items, tsbSEFont16);
            setting.common.StepEditorFontSize = EditorFontSize.Large16;
            SetStepEditor();
            ClearInputMode();

        }




        /// <summary>
        /// ツールバーをメニューの下に横一列で並べる (デザイナ上の配置に依存しない)
        /// </summary>
        private void ArrangeToolStrips()
        {
            ToolStripPanel panel = toolStripContainer1.TopToolStripPanel;
            ToolStrip[] strips = { toolStrip1, toolStrip2, toolStrip3 };

            foreach (ToolStrip strip in strips)
                panel.Controls.Remove(strip);

            // メニューのすぐ下の行に、左から順に位置を指定して結合する
            int x = 0;
            int y = menuStrip1.Bottom;
            foreach (ToolStrip strip in strips)
            {
                panel.Join(strip, x, y);
                x = strip.Right;
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // 画面の大きさが決まってから並べる
            ArrangeToolStrips();
        }

        private void Initial()
        {
            InitializeComponent();
            
            // アプリのアイコン (小さい表示では、専用に描いたサイズが使われる)
            using (var st = typeof(frmMain).Assembly.GetManifestResourceStream("Remcoposer64.ico"))
                Common.Common.AppIcon = new Icon(st);
            Icon = Common.Common.AppIcon;

            // ログの出力先が決まるように、最初の出力より前に設定する
            Common.Common.SetExecutablePath(Application.ExecutablePath);

            Log.Write(LogLevel.Information, "Start initialization.");

            statusTimer.Interval = 10_000;
            statusTimer.Tick += (s, e) =>
            {
                tsmiStatusLabel.Text = "";
                statusTimer.Stop();
            };

            dockPanel1.Theme = vS2015DarkTheme1;
            dockPanel1.DocumentStyle = DocumentStyle.DockingSdi;

            setting = Setting.Load();



            undoMng = new UndoRedoManager.UndoRedoManager();
            undoMng.UpdateUndoRedo = () =>
            {
                UpdateTitle();
            };

            measInfoMng = new MeasureInfoManager();

            player = new RmPlayer(setting);
            player.Vsti = vstiEngine;
            player.InitialPlay();

            switch (setting.midiOut.CurrentDev)
            {
                case 0:
                default:
                    SelectPresetButton(toolStrip1.Items, tsbMIDIOut_A);
                    break;
                case 1:
                    SelectPresetButton(toolStrip1.Items, tsbMIDIOut_B);
                    break;
                case 2:
                    SelectPresetButton(toolStrip1.Items, tsbMIDIOut_C);
                    break;
                case 3:
                    SelectPresetButton(toolStrip1.Items, tsbMIDIOut_D);
                    break;
                case 4:
                    SelectPresetButton(toolStrip1.Items, tsbMIDIOut_E);
                    break;
                case 5:
                    SelectPresetButton(toolStrip1.Items, tsbMIDIOut_F);
                    break;
                case 6:
                    SelectPresetButton(toolStrip1.Items, tsbMIDIOut_G);
                    break;
            }

            switch (setting.common.TrackEditorRow)
            {
                case 1:
                default:
                    SelectPresetButton(toolStrip2.Items, tsbTrackRow1);
                    break;
                case 2:
                    SelectPresetButton(toolStrip2.Items, tsbTrackRow2);
                    break;
                case 3:
                    SelectPresetButton(toolStrip2.Items, tsbTrackRow3);
                    break;
            }

            switch (setting.common.StepEditorFontSize)
            {
                case EditorFontSize.Small8:
                    SelectPresetButton(toolStrip3.Items, tsbSEFont8);
                    break;
                case EditorFontSize.Medium12:
                    SelectPresetButton(toolStrip3.Items, tsbSEFont12);
                    break;
                case EditorFontSize.Large16:
                default:
                    SelectPresetButton(toolStrip3.Items, tsbSEFont16);
                    break;
            }

            // 起動時に指定されたファイルがあれば、前回のファイルより優先する
            if (startupFile != null || (setting.ui.OpenFiles != null && setting.ui.OpenFiles.Count > 0))
            {
                string fn = startupFile ?? setting.ui.OpenFiles[0];
                if (File.Exists(fn)) ImportMidiFile(fn, false);
            }

            RestoreLayout();
            RestoreFormStatus();

            opePanel?.SetMarker(currentProject);

            UpdateRecentFiles();
            //SetupDragDrop(this);
        }

        private void SaveFormStatus()
        {
            setting.ui.FormMain = SaveFormStatus(this);
            setting.ui.FormOpePanel = SaveFormStatus(opePanel);
            setting.ui.FormLogViewer = SaveFormStatus(logViewer);
            setting.ui.FormInformation = SaveFormStatus(info);
        }

        private Setting.formStatus SaveFormStatus(Form frm)
        {
            if (frm == null) return null;

            Rectangle rc = frm.WindowState == FormWindowState.Normal
                ? frm.Bounds
                : frm.RestoreBounds;
            Screen currentScreen = Screen.FromControl(frm);

            return new Setting.formStatus
            {
                X = rc.X,
                Y = rc.Y,
                Width = rc.Width,
                Height = rc.Height,
                State = frm.WindowState,
                ScreenDeviceName = currentScreen.DeviceName,
                Visible = frm.Visible
            };
        }

        private void RestoreFormStatus()
        {
            RestoreFormStatus(this, setting.ui.FormMain);
            RestoreFormStatus(opePanel, setting.ui.FormOpePanel, true);
            RestoreFormStatus(logViewer, setting.ui.FormLogViewer, true);
            RestoreFormStatus(info, setting.ui.FormInformation, true);
        }

        private void RestoreFormStatus(Form frm, Setting.formStatus fs, bool restoreVisible = false)
        {
            if (fs == null) return;
            if (fs.Width < 100 || fs.Height < 100) return;

            frm.StartPosition = FormStartPosition.Manual;

            Rectangle rc = new Rectangle(
                fs.X,
                fs.Y,
                fs.Width,
                fs.Height
            );

            long visiblePixels = Screen.AllScreens
                .Select(s => Rectangle.Intersect(s.WorkingArea, rc))
                .Sum(r => (long)r.Width * r.Height);

            bool visible = visiblePixels >= 100L * 100L;

            if (!visible)
            {
                Screen primary = Screen.PrimaryScreen;
                if (primary == null) return;

                rc = primary.WorkingArea;
                frm.SetBounds(
                    rc.X + 100,
                    rc.Y + 100,
                    Math.Min(1280, rc.Width),
                    Math.Min(900, rc.Height)
                );
            }
            else
            {
                frm.SetBounds(
                    fs.X,
                    fs.Y,
                    fs.Width,
                    fs.Height
                );
            }

            frm.WindowState =
                fs.State == FormWindowState.Maximized
                    ? FormWindowState.Maximized
                    : FormWindowState.Normal;

            if (restoreVisible) frm.Visible = fs.Visible;
        }

        private void ImportMidiFile()
        {
            var ofd = new OpenFileDialog();
            ofd.Filter = "All support files (*.mid;*.rcp;*.g36)|*.mid;*.rcp;*.g36|MIDI Files (*.mid)|*.mid|RCP Files (*.rcp;*.g36)|*.rcp;*.g36";

            if (ofd.ShowDialog() != DialogResult.OK)
                return;

            //if (dockPanel1.Contents.Count < MAX_OPEN_FILES)
            ImportMidiFile(ofd.FileName);
            undoMng.Clear();
        }

        /// <summary>
        /// Opens a file dialog and imports the selected MIDI-compatible file.
        /// </summary>
        /// <param name="fileType">Identifies the MIDI file type.</param>
        private void ExportMidiFile(int fileType)
        {
            var sfd = new SaveFileDialog();
            switch (fileType)
            {
                case 0:
                    sfd.Filter = "Standard MIDI files format 0 (*.mid)|*.mid|All Files (*.*)|*.*";
                    break;
                case 1:
                    sfd.Filter = "Standard MIDI files format 1 (*.mid)|*.mid|All Files (*.*)|*.*";
                    break;
                case 2:
                    sfd.Filter = "RCP files (*.rcp)|*.rcp|All Files (*.*)|*.*";
                    break;
                case 3:
                    sfd.Filter = "G36 files (*.g36)|*.g36|All Files (*.*)|*.*";
                    break;
            }

            if (sfd.ShowDialog() != DialogResult.OK)
                return;

            ExportMidiFile(sfd.FileName, fileType);
            undoMng.Clear();
        }


        private void ImportMidiFile(string fileName, bool openForm = true)
        {
            CloseProject();
            undoMng.Clear();

            MIDIProject project = null;

            string ext = Path.GetExtension(fileName).ToLower();
            if (ext == ".mid")
            {
                // SMF → RMC 変換器を作成
                ImportStandardMIDI importer = new ImportStandardMIDI(fileName, setting);
                // プロジェクトをロード
                try
                {
                    project = importer.Load();
                }
                catch { }
            }
            else if (ext == ".rcp" || ext == ".g36")
            {
                // RCP → RMC 変換器を作成
                ImportRcp importer = new ImportRcp(fileName, setting);
                // プロジェクトをロード
                project = importer.Load();
            }
            else if (ext == ".rmc")
            {
                project = MIDIProject.Load(fileName);
            }

            if (project == null)
            {
                Log.Write(LogLevel.Error, $"Import {fileName} is fail.");
                return;
            }

            Log.Write(LogLevel.Information, $"Import {fileName} is success.");

            //projects.Add(project);
            currentProject = project;

            AddProjectTab(project, openForm);
            UpdateTitle();
            UpdateInformation(project);
        }

        private void ExportMidiFile(string fileName, int fileType = 0)
        {
            bool result = false;
            Exporter exporter = null;

            string ext = Path.GetExtension(fileName).ToLower();

            // SMF / RCP / G36 には VSTi パレットを保存できない
            if (currentProject != null && currentProject.Track.Any(t => currentProject.FindVsti(t.VstiId) != null))
            {
                Common.CenteredMessageBox.Show(this, "VSTi information is not saved in SMF / RCP / G36 files.",
                                "Export", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (ext == ".mid")
            {
                // StandardMIDIExporter を作成
                exporter = new ExportStandardMIDI(fileName, fileType, setting, currentProject);
            }
            else if (ext == ".rcp" || ext == ".g36")
            {
                // RCPExporter を作成
                exporter = new ExportRCP(fileName, fileType - 2, setting, currentProject);
            }

            try
            {
                result = exporter.Save();
            }
            catch
            {
                result = false;
            }

            if (!result)
            {
                Log.Write(LogLevel.Error, $"Failed to export {fileName}.");
                Common.CenteredMessageBox.Show(this, $"Failed to export {fileName}.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Log.Write(LogLevel.Information, $"Export {fileName} is success.");

        }

        private void AddProjectTab(MIDIProject project, bool openForm)
        {
            // 新しいタブページを作成
            frmProject = new frmProject(this, project)
            {
                Text = project.Information.FileName,
                Tag = project // プロジェクトをTAGに紐づける
            };
            project.parentForm = frmProject;
            currentProject = project;
            measInfoMng.Build(currentProject);
            opePanel?.SetMarker(currentProject);
            vstiPalette?.SetProject(currentProject);

            TrackEditorControl trackEditor = new TrackEditorControl();

            trackEditor.Dock = DockStyle.Fill;

            trackEditor.SetContext(
                project,
                setting,
                player,
                undoMng);

            trackEditor.TrackDoubleClicked +=
                TrackEditor_TrackDoubleClicked;

            trackEditor.SetHeaderLine(setting.common.TrackEditorRow);

            frmProject.Controls.Add(trackEditor);

            //SetupDragDrop(frmProject);
            //SetupDragDrop(trackEditor);

            // タブを追加
            if (openForm)
            {
                frmProject.Show(dockPanel1, DockState.Document);
                trackEditor.SetInitialSplitDistance();

                // そのタブを選択
                frmProject.Activate();
                trackEditor.StretchZoom();
            }

            undoMng.Clear();
        }

        private void TrackEditor_TrackDoubleClicked(object sender, TrackDoubleClickEventArgs e)
        {
            MIDITrack trk = e.TrackNode.Value;

            MIDIPart part = e.Part ?? trk.getStartPartNode()?.Value;

            if (part == null)
                return;

            frmStepEditor frm =
                new frmStepEditor(
                    this,
                    trk,
                    part,
                    undoMng);

            stepEditors.Add(frm);

            frm.Show(
                dockPanel1, DockState.Float);
            //new Rectangle(0, 0, 816, 480));

            frm.Size = new Size(816, 480);

            // パートの上をダブルクリックした場合は、その位置にカーソルを合わせる
            // (表示行数が決まるように、サイズを設定した後で行う)
            if (e.Part != null)
                frm.MoveCursorToTick(e.Tick);
        }

        private void UpdateInformation(MIDIProject project)
        {
            //frmInformation info = new frmInformation(project);
            //info.Show(dockPanel1, new Rectangle(0, 0, 640, 480));
            //info.Size = new Size(640, 480);
        }

        private void SelectPresetButton(ToolStripItemCollection collection, ToolStripButton selected)
        {
            foreach (ToolStripItem item in collection)
            {
                if (item is ToolStripButton btn)
                {
                    btn.Checked = (btn == selected);
                }
            }
        }

        private void dockPanel1_ActiveContentChanged(object sender, EventArgs e)
        {
            var active = dockPanel1.ActiveContent as frmProject;
            if (active != null)
            {
                currentProject = (MIDIProject)active.Tag;
                // StepEditor がアクティブ
            }
        }

        private void dockPanel1_ActiveDocumentChanged(object sender, EventArgs e)
        {
            var active = dockPanel1.ActiveDocument as frmProject;
            if (active != null)
            {
                currentProject = (MIDIProject)active.Tag;
            }
        }

        public void CloseProject()
        {
            List<object> lst = new List<object>();
            foreach (var ctrl in dockPanel1.Contents) lst.Add(ctrl);
            for (int i = 0; i < lst.Count; i++)
            {
                try
                {
                    if (lst[i] is frmStepEditor) ((frmStepEditor)lst[i]).Close();
                    //if (lst[i] is frmInformation)
                    //    ((frmInformation)lst[i]).Close();
                }
                catch
                {
                    ;
                }
            }
            //Application.DoEvents();
            try
            {
                //frmProject[i].DockState = DockState.Float;
                //Application.DoEvents();
                //Application.DoEvents();
                frmProject?.Close();
            }
            catch
            {
                ;
            }

            info?.Close();
            info = null;

            //Application.DoEvents();

            // frmProjectを閉じるとメインフォームがバグる現象を回避する
            //this.Size = new Size(this.Width - 1, this.Height - 1);
            //Application.DoEvents();
            //this.Size = new Size(this.Width + 1, this.Height + 1);
            //Application.DoEvents();
            //dockPanel1.Update();
            //Application.DoEvents();

            //projects.Clear();
            UnloadAllVsti();
            currentProject = null;
            vstiPalette?.SetProject(null);
            undoMng.Clear();

        }


        private void RestoreLayout()
        {
            logViewer = new frmLogViewer(setting);
            logViewer.afterClose = () =>
            {
                logViewer = null;
            };

            opePanel = new frmOpePanel(this);
            opePanel.afterClose = () =>
            {
                opePanel = null;
            };

            info = new frmInformation(currentProject);
            info.afterClose = () =>
            {
                info = null;
            };

            string fullPath = Path.Combine(Common.Common.settingFilePath, Common.Common.cntLayoutFileName);
            if (File.Exists(fullPath))
                dockPanel1.LoadFromXml(fullPath, DeserializeDockContent);

            if (logViewer.DockState == DockState.Unknown)
            {
                logViewer.Show(dockPanel1, new Rectangle(0, 0, 816, 489));
                logViewer.Size = new Size(816, 489);
            }

            if (opePanel.DockState == DockState.Unknown)
            {
                opePanel.Show(dockPanel1, new Rectangle(0, 0, 372, 121));
                opePanel.Size = new Size(372, 121);
            }
        }

        private IDockContent DeserializeDockContent(string persistString)
        {
            if (frmProject != null && persistString.IndexOf(nameof(frmProject)) >= 0) return frmProject;
            else if (logViewer != null && persistString.IndexOf(nameof(frmLogViewer)) >= 0) return logViewer;
            else if (opePanel != null && persistString.IndexOf(nameof(frmOpePanel)) >= 0) return opePanel;
            else if (info != null && persistString.IndexOf(nameof(frmInformation)) >= 0) return info;
            // パレットは、終了時に開いていた場合だけレイアウトに含まれる
            else if (persistString.IndexOf(nameof(frmVstiPalette)) >= 0) return vstiPalette ??= CreateVstiPalette();
            else if (persistString.IndexOf(nameof(frmStepEditor)) >= 0)
            {
                if (currentProject == null) return null;
                string[] parts = persistString.Split(',');
                if (parts.Length < 3) return null;
                string className = parts[0];
                int trackNumber = int.Parse(parts[1]);
                int partNumber = int.Parse(parts[2]);
                MIDITrack trk = null;
                MIDIPart prt = null;
                try
                {
                    trk = currentProject.Track.ElementAt(trackNumber);
                    prt = trk.Part.ElementAt(partNumber);
                }
                catch
                {
                    trk = null;
                    prt = null;
                }
                if (trk == null || prt == null) return null;
                frmStepEditor fse = new frmStepEditor(this, trk, prt, undoMng);
                stepEditors.Add(fse);
                return fse;
            }

            return null;
        }

        public void CloseStepEditor(frmStepEditor frmStepEditor)
        {
            for (int i = 0; i < stepEditors.Count; i++)
            {
                var frm = stepEditors[i];
                if (frm != frmStepEditor) continue;

                stepEditors.Remove(frm);
                break;
            }
        }

        private void timerScreen_Tick(object sender, EventArgs e)
        {

            if (player == null || player.GetMusicState() != RmPlayer.PlayerState.Processing) return;

            if (player.GetSkipCounter() > 0) timerScreen.Interval = 100;
            else timerScreen.Interval = 20;

            // Update StepEditor 
            foreach (var stepeditor in stepEditors)
            {
                stepeditor.Refresh();
            }

            // Update TrackEditor
            foreach (var cnt in dockPanel1.Contents)
            {
                if (cnt is frmProject
                    && ((frmProject)cnt).Tag == currentProject
                    && player.GetPlayingProject() == currentProject)
                {
                    foreach (var cnt2 in ((frmProject)cnt).Controls)
                    {
                        if (cnt2 is TrackEditorControl)
                        {
                            ((TrackEditorControl)cnt2).ScrollPlayingMarker();
                        }
                    }
                }
            }

            MIDIParam prms = player.GetMIDIParam(0);
            if (prms != null)
            {
                Encoding enc = Encoding.ASCII;
                letter = enc.GetString(prms.LCDDisplayLetter).Trim();
                if (letter != oldletter)
                {
                    oldletter = letter;
                    Log.Write(LogLevel.Information, letter);
                }
            }

        }

        private string letter;
        private string oldletter;

        private static readonly HashSet<string> SupportedExtensions =
    new(StringComparer.OrdinalIgnoreCase)
    {
                ".rcp",
                ".g36",
                ".mid",
                ".midi"
    };

        private void dockPanel1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private const int MAX_OPEN_FILES = 1;

        private void dockPanel1_DragDrop(object sender, DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
                return;

            CloseProject();
            undoMng.Clear();

            string[] files =
                (string[])e.Data.GetData(DataFormats.FileDrop);

            OpenFile(files[0]);
            //foreach (string file in files)
            //{
            //    if (dockPanel1.Contents.Count < MAX_OPEN_FILES)
            //    {
            //        OpenPath(file);
            //    }
            //}
        }

        /// <summary>
        /// ファイル・フォルダ共通入口
        /// </summary>
        private void OpenPath(string path)
        {
            foreach (string file in EnumerateSupportedFiles(path))
            {
                if (dockPanel1.Contents.Count < MAX_OPEN_FILES)
                    OpenFile(file);
            }
        }

        /// <summary>
        /// ファイルならそのまま返す
        /// フォルダなら再帰で取得
        /// </summary>
        private IEnumerable<string> EnumerateSupportedFiles(string path)
        {
            if (File.Exists(path))
            {
                if (IsSupportedFile(path))
                {
                    yield return path;
                }

                yield break;
            }

            if (!Directory.Exists(path))
                yield break;

            foreach (string file in Directory.EnumerateFiles(
                         path,
                         "*.*",
                         SearchOption.AllDirectories))
            {
                if (IsSupportedFile(file))
                {
                    yield return file;
                }
            }
        }

        private bool IsSupportedFile(string filename)
        {
            string ext = Path.GetExtension(filename);

            return SupportedExtensions.Contains(ext);
        }

        /// <summary>
        /// 実際の読み込み
        /// </summary>
        private void OpenFile(string filename)
        {
            CloseProject();
            undoMng.Clear();

            try
            {
                string ext = Path.GetExtension(filename);

                switch (ext.ToLowerInvariant())
                {
                    case ".rcp":
                    case ".g36":
                        ImportMidiFile(filename);
                        break;

                    case ".mid":
                    case ".midi":
                        ImportMidiFile(filename);
                        break;
                }

                UpdateTitle();
            }
            catch (Exception ex)
            {
                Log.Write(LogLevel.Error, $"Error! open file[{filename}]\r\n{ex.Message}");
            }
        }

        public bool GetScrollLockState()
        {
            return player.GetMusicState() != RmPlayer.PlayerState.Stopped;
        }

        private void tsmiCloseSequenceFile_Click(object sender, EventArgs e)
        {
            CloseProject();
            undoMng.Clear();
        }

        private void fileToolStripMenuItem_DropDownOpening(object sender, EventArgs e)
        {

        }

        public void UpdateTitle()
        {
            if (currentProject == null)
            {
                this.Text = "Remcoposer64";
                return;
            }

            currentProject.Information.UpdateFlag = HasUnsavedChanges() ? "*" : "";
            this.Text = $"{currentProject.Information.Title} {currentProject.Information.UpdateFlag}";
        }

        internal void SetFirstFrame()
        {
            player.StopPlayback();
            player.SetFirstFrame();
            frmProject.SetCanvasScrollX(0);
            frmProject.Refresh();
        }

        internal void Play(MarkerPoint mp)
        {
            if (currentProject == null)
            {
                Common.CenteredMessageBox.Show(this, "There are no projects to play.");
                return;
            }

            Stop();

            //player.InitialPlay();
            PrepareVsti();
            player.PlayMusic(currentProject, mp);
        }

        internal void RefreshTrackEditor()
        {
            measInfoMng.Build(currentProject);
            opePanel.SetMarker(currentProject);
            frmProject.RefreshTrackEditor();
        }

        private void SetDevice()
        {
            // 演奏停止し、発音を消音し、更にMIDIデバイスをクローズする
            player.StopPlayback();
            player.Close();

            if (frmProject == null) return;

            // MIDIデバイスの表示を更新する
            try
            {
                MIDIProject project = (MIDIProject)frmProject.Tag;
                TrackEditorControl tec = (TrackEditorControl)frmProject.Controls[0];
                tec.SetContext(project, setting, player, undoMng);
                tec.Refresh();
            }
            catch (Exception e)
            {
                Log.ForcedWrite(e);
            }

            // MIDIデバイスをオープンする
            player = new RmPlayer(setting);
            player.Vsti = vstiEngine;
            player.InitialPlay();

        }

        private void SetTrackEditorRow()
        {

            // MIDIデバイスの表示を更新する
            try
            {
                TrackEditorControl tec = (TrackEditorControl)frmProject.Controls[0];
                tec.SetHeaderLine(setting.common.TrackEditorRow);
            }
            catch (Exception e)
            {
                Log.ForcedWrite(e);
            }

        }

        private void SetStepEditor()
        {
            List<frmStepEditor> lst = new List<frmStepEditor>();
            foreach (var ctrl in dockPanel1.Contents)
            {
                if (!(ctrl is frmStepEditor)) continue;
                frmStepEditor fse = (frmStepEditor)ctrl;
                lst.Add(fse);
            }
            for (int i = 0; i < lst.Count; i++)
            {
                lst[i].Close();//.UpdateFontSize();
            }

        }

        internal void NotePreview(PlayNoteEventArgs e)
        {
            if (e.VstiId != null)
            {
                PreviewVsti(e.VstiId, e.Channel, e.KeyNumber);
                return;
            }
            if (e.DeviceNumber < 0) return;

            List<(int, int, ProjectData.Events.MIDIEvent)> lst = new();
            ProjectData.Events.MIDINoteEvent evt = new ProjectData.Events.MIDINoteEvent
            {
                KeyNumber = e.KeyNumber,
                ST = setting.stepEditor.NotePreviewST,
                GT = setting.stepEditor.NotePreviewGT,
                Vel = setting.stepEditor.NotePreviewVel
            };
            lst.Add((e.DeviceNumber, e.Channel, evt));

            player.FirePreview(lst);
        }

        private void testToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            //if (currentProject == null)
            //{
            //    MessageBox.Show("再生するプロジェクトがありません。");
            //    return;
            //}

            //Stop();

            ////player.InitialPlay();
            //player.PlayTrack(currentProject);
        }

        public void PlayMeasureOrPointRequested(PlayMeasureOrPointEventArgs e)
        {
            if (currentProject == null)
            {
                Common.CenteredMessageBox.Show(this, "There are no projects to play.");
                return;
            }

            bool flg = true;
            if (e.isMeasureMode && setting.player.QuickMeasure) flg = false;
            if (player.GetTrackPlayerState() == RmPlayer.PlayerState.Processing
                || player.GetMusicState() == RmPlayer.PlayerState.Processing) flg = true;
            Stop(flg);

            //player.InitialPlay();
            PrepareVsti();
            player.PlayTrack(currentProject, e.isMeasureMode, e.TargetTrack, e.StartEvent, e.EndEvent);
        }


        protected override bool ProcessCmdKey(ref System.Windows.Forms.Message msg, System.Windows.Forms.Keys keyData)
        {
            // VSTi パレットの入力中は、キーをセルに渡す
            if (vstiPalette != null && vstiPalette.IsEditing) return base.ProcessCmdKey(ref msg, keyData);

            var info = setting.shortcut.ProcessKey(ShortCutKey.enmCategory.Common, keyData);
            if (info != null)
            {
                ExecuteShortcut(info);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        public void ExecuteShortcut(ShortCutKeyInfo info)
        {
            if (info == null) return;

            DispStatus($"{info}:{info.displayName}");

            switch (info.func)
            {
                case ShortCutKey.enmContent.Play:
                    Play();
                    break;

                case ShortCutKey.enmContent.Stop:
                    Stop();
                    break;

                case ShortCutKey.enmContent.FileOpen:
                    FileOpen();
                    break;

                case ShortCutKey.enmContent.FileSave:
                    FileSave();
                    break;

                case ShortCutKey.enmContent.Marker0:
                    if (currentProject == null || currentProject.Information == null || currentProject.Information.Markers == null
                        || currentProject.Information.Markers.Count < 1) return;
                    Play((MarkerPoint)currentProject.Information.Markers[0]);
                    break;

                case ShortCutKey.enmContent.Marker1:
                    if (currentProject == null || currentProject.Information == null || currentProject.Information.Markers == null
                        || currentProject.Information.Markers.Count < 2) return;
                    Play((MarkerPoint)currentProject.Information.Markers[1]);
                    break;

                case ShortCutKey.enmContent.Marker2:
                    if (currentProject == null || currentProject.Information == null || currentProject.Information.Markers == null
                        || currentProject.Information.Markers.Count < 3) return;
                    Play((MarkerPoint)currentProject.Information.Markers[2]);
                    break;

                case ShortCutKey.enmContent.Marker3:
                    if (currentProject == null || currentProject.Information == null || currentProject.Information.Markers == null
                        || currentProject.Information.Markers.Count < 4) return;
                    Play((MarkerPoint)currentProject.Information.Markers[3]);
                    break;

                case ShortCutKey.enmContent.Marker4:
                    if (currentProject == null || currentProject.Information == null || currentProject.Information.Markers == null
                        || currentProject.Information.Markers.Count < 5) return;
                    Play((MarkerPoint)currentProject.Information.Markers[4]);
                    break;

                case ShortCutKey.enmContent.Marker5:
                    if (currentProject == null || currentProject.Information == null || currentProject.Information.Markers == null
                        || currentProject.Information.Markers.Count < 6) return;
                    Play((MarkerPoint)currentProject.Information.Markers[5]);
                    break;

                case ShortCutKey.enmContent.Marker6:
                    if (currentProject == null || currentProject.Information == null || currentProject.Information.Markers == null
                        || currentProject.Information.Markers.Count < 7) return;
                    Play((MarkerPoint)currentProject.Information.Markers[6]);
                    break;

                case ShortCutKey.enmContent.Marker7:
                    if (currentProject == null || currentProject.Information == null || currentProject.Information.Markers == null
                        || currentProject.Information.Markers.Count < 8) return;
                    Play((MarkerPoint)currentProject.Information.Markers[7]);
                    break;

                case ShortCutKey.enmContent.Marker8:
                    if (currentProject == null || currentProject.Information == null || currentProject.Information.Markers == null
                        || currentProject.Information.Markers.Count < 9) return;
                    Play((MarkerPoint)currentProject.Information.Markers[8]);
                    break;

                case ShortCutKey.enmContent.Marker9:
                    if (currentProject == null || currentProject.Information == null || currentProject.Information.Markers == null
                        || currentProject.Information.Markers.Count < 10) return;
                    Play((MarkerPoint)currentProject.Information.Markers[9]);
                    break;
            }
        }

        public void DispStatus(string msg)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(DispStatus), msg);
                return;
            }

            tsmiStatusLabel.Text = msg;

            statusTimer.Stop();
            statusTimer.Start();
        }

        private void tsmiAbout_Click(object sender, EventArgs e)
        {
            AboutBox1 frm= new AboutBox1();
            frm.ShowDialog();
        }

        private void UpdateRecentFiles()
        {
            tsmiRecentFiles.DropDownItems.Clear();
            if (setting.ui.RecentFiles == null) return;
            foreach (string fn in setting.ui.RecentFiles)
            {
                if (string.IsNullOrEmpty(fn))
                {
                    continue;
                }
                ToolStripMenuItem tsmi = new ToolStripMenuItem(fn);
                tsmi.Click += tsmiRecentFile_Click;
                tsmiRecentFiles.DropDownItems.Add(tsmi);
            }
        }

        private void tsmiRecentFile_Click(object sender, EventArgs e)
        {
            string fn = ((ToolStripMenuItem)sender).Text;
            OpenFile(fn);
        }

        private void AddRecentFile(string fileName)
        {
            List<string> lst = new List<string>();
            lst.Add(fileName);
            if (setting.ui.RecentFiles != null)
            {
                foreach (string fn in setting.ui.RecentFiles)
                {
                    bool flg = false;
                    for (int i = 0; i < lst.Count; i++)
                    {
                        if (lst[i] == fn)
                        {
                            flg = true;
                            break;
                        }
                    }

                    if (!flg && !string.IsNullOrEmpty(fn)) lst.Add(fn);
                    if (lst.Count == setting.ui.RecentFilesMaxCount) break;
                }
            }

            setting.ui.RecentFiles = lst;
        }

    }
}
