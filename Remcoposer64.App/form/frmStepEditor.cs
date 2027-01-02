using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.StepEditorPanelControl;
using Remcoposer64.StepEditorPanelControl.EventArgs;
using Remcoposer64.SysExEditorPanel;
using System.Runtime.InteropServices;
using WeifenLuo.WinFormsUI.Docking;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Remcoposer64.App.form
{
    public partial class frmStepEditor : DockContent
    {
        private frmMain parent;
        private MIDITrack trk;
        private MIDIPart prt;
        private UndoRedoManager.UndoRedoManager mng;

        public frmStepEditor()
        {
            InitializeComponent();
        }

        public frmStepEditor(frmMain parent, MIDITrack trk, MIDIPart prt, UndoRedoManager.UndoRedoManager mng)
        {
            InitializeComponent();

            this.parent = parent;
            this.trk = trk;
            this.prt = prt;
            this.mng = mng;

            stepEditorPanel1.SetTrackData(trk);
            stepEditorPanel1.SetPartData(prt);
            stepEditorPanel1.Init(mng);
            stepEditorPanel1.InputModeChanged += stepEditorPanel1_InputModeChanged;
            stepEditorPanel1.ExitStepEditor += stepEditorPanel1_ExitStepEditor;
            stepEditorPanel1.SysExEditRequested = ExecuteSysExEditor;
            stepEditorPanel1.UsrExEditRequested = ExecuteUsrExEditor;
            stepEditorPanel1.GetInitialKey = () =>
            {
                MIDIProject prj = parent.CurrentProject;
                return prj != null && prj.Track.Contains(trk) ? prj.Information.Key : 0;
            };
            stepEditorPanel1.PlayNoteRequested += StepEditorPanel1_PlayNoteRequested;
            stepEditorPanel1.PlayMeasureOrPointRequested += StepEditorPanel1_PlayMeasureOrPointRequested;
            stepEditorPanel1.GetScrollLockState = GetScrollLockState;
            //stepEditorPanel1.KeyDownEvent += StepEditorPanel1_KeyDown;
            stepEditorPanel1.RefreshTrackEditorEvent += StepEditorPanel1_RefreashTrackEditorEvent;
            stepEditorPanel1.ShortCut = parent.setting.shortcut;
            stepEditorPanel1.ShortCutEvent += StepEditorPanel1_ShortCutEvent;
            stepEditorPanel1.DiapStatusEvent += StepEditorPanel1_DiapStatusEvent;

            UpdateFormTitle();
        }

        /// <summary>パート先頭からの位置 (tick) のイベントへカーソルを移動する</summary>
        public void MoveCursorToTick(long tick)
        {
            stepEditorPanel1.MoveCursorToTick(tick);
            stepEditorPanel1.Focus();
        }

        private void StepEditorPanel1_DiapStatusEvent(string msg)
        {
            parent.DispStatus(msg);
        }

        private void StepEditorPanel1_PlayMeasureOrPointRequested(object sender, StepEditorPanel.EventArgs.PlayMeasureOrPointEventArgs e)
        {
            //e.TargetTrack = trk;
            parent.PlayMeasureOrPointRequested(e);
        }

        private void StepEditorPanel1_RefreashTrackEditorEvent(object sender, EventArgs e)
        {
            parent.RefreshTrackEditor();
        }

        protected override string GetPersistString()
        {
            // クラス名と固有の情報を区切り文字（例:カンマやパイプ）で結合する
            return $"{GetType().ToString()},{trk.Number},{prt.Number}";
        }


        //private void StepEditorPanel1_KeyDown(object sender, KeyEventArgs e)
        //{
        //    var info = parent.setting.shortcut.ProcessKey(ShortCutKey.enmCategory.Common, e.KeyData);
        //    if (info != null)
        //    {
        //        parent.ExecuteShortcut(info);
        //    }
        //}
        private void StepEditorPanel1_ShortCutEvent(ShortCutKeyInfo info)
        {
            parent.ExecuteShortcut(info);
        }



        private bool GetScrollLockState()
        {
            return parent.GetScrollLockState();
        }

        private void stepEditorPanel1_InputModeChanged(object sender, ModeChangedEventArgs e)
        {
            tsslIsOverwrite.Text = e.IsOverwrite ? "OVR" : "INS";
        }

        private void stepEditorPanel1_ExitStepEditor(object sender, EventArgs e)
        {
            parent.CloseStepEditor(this);
            this.Close();
        }

        private bool ExecuteUsrExEditor(int no)
        {
            MIDIProject prj = parent.CurrentProject;
            // 別のプロジェクトがアクティブな場合は、取り違えないように何もしない
            if (prj == null || !prj.Track.Contains(trk))
            {
                System.Media.SystemSounds.Beep.Play();
                return false;
            }

            prj.UserExclusive ??= new List<MIDIUserExclusive>();
            // 未定義の番号は空の状態で開き、確定したときだけ登録する
            MIDIUserExclusive ux = no < prj.UserExclusive.Count ? prj.UserExclusive[no] : new MIDIUserExclusive();
            byte[] data = ux.Exclusive ?? new byte[] { 0xF0, 0xF7 };
            SysExEditResult result = ExecuteSysExEditor(new SysExEditRequest { Name = ux.Name, RawData = data });

            // キャンセルや変更なしの場合は履歴に積まない
            bool sameData = ReferenceEquals(result.RawData, data)
                || (result.RawData != null && result.RawData.AsSpan().SequenceEqual(data));
            if (sameData && result.Name == ux.Name) return false;

            // 本体は曲全体で共有する定義なので、StepEditor の Undo/Redo の対象にしない
            ux.Exclusive = result.RawData;
            ux.Name = result.Name;

            while (prj.UserExclusive.Count <= no)
                prj.UserExclusive.Add(new MIDIUserExclusive());
            prj.UserExclusive[no] = ux;
            stepEditorPanel1.Invalidate();

            // RCP は 25 byte、G36 は 26 byte (F0 を含む) までしか保存できない。末尾の F7 の埋め草は数えない
            int length = result.RawData?.Length ?? 0;
            while (length > 1 && result.RawData[length - 1] == 0xF7) length--;
            if (length > 24)
                CenteredMessageBox.Show(
                    this,
                    "Because \"UsrExc\" is a long string, the end may be truncated when exported in RCP/G36 format. \n(RCP is limited to 24 bytes and G36 to 25 bytes, excluding the terminating F7.)",
                    "UsrExc", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            return true;
        }

        private SysExEditResult ExecuteSysExEditor(SysExEditRequest request)
        {
            Form sysExEditor = new frmSysExEditor();
            // エディタ内の操作は専用の履歴にする (StepEditor の Undo に混ぜない)
            ((frmSysExEditor)sysExEditor).SetContext(parent.setting, new UndoRedoManager.UndoRedoManager());
            ((frmSysExEditor)sysExEditor).SetData(request.Name, request.RawData);
            if (sysExEditor.ShowDialog() == DialogResult.OK)
            {
                SysExEditResult result = new SysExEditResult
                {
                    RawData = ((frmSysExEditor)sysExEditor).EditedData,
                    Name = ((frmSysExEditor)sysExEditor).EditedName
                };
                return result;
            }
            else
            {
                SysExEditResult result = new SysExEditResult
                {
                    RawData = request.RawData,
                    Name = request.Name
                };
                return result;
            }
        }


        [DllImport("kernel32.dll")]
        public static extern bool Beep(int frequency, int duration);

        private void StepEditorPanel1_PlayNoteRequested(object sender, PlayNoteEventArgs e)
        {
            if(parent.setting.stepEditor.NotePreview)
                parent.NotePreview(e);

            //double freq = 440.0 * Math.Pow(2.0, (e.KeyNumber - 69) / 12.0);
            //Beep((int)freq, 200);
        }

        private void frmStepEditor_Shown(object sender, EventArgs e)
        {
            stepEditorPanel1.FontSize = parent.setting.common.StepEditorFontSize;  //EditorFontSize.Medium12;
            stepEditorPanel1.RefreshScrollBar();
        }

        private void UpdateFormTitle()
        {
            string trkNm = trk != null ? trk.Name.Trim() : "(Unknown)";
            string prtNm = prt != null ? prt.Name.Trim() : "(Unknown)";
            string upd = stepEditorPanel1.UpdateFlg ? "*" : "";
            this.Text = $"{trkNm} : {prtNm} {upd}";
            //this.Text = $"Step Editor - ( {trkNm} : {prtNm} ){upd}";

            tsslIsOverwrite.Text = stepEditorPanel1.OverwriteMode ? "OVR" : "INS";
        }

        internal void UpdateFontSize()
        {
            //stepEditorPanel1.FontSize = parent.setting.common.StepEditorFontSize;  //EditorFontSize.Medium12;
            stepEditorPanel1.SetFontSize(parent.setting.common.StepEditorFontSize);
        }
    }
}
