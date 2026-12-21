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

        private SysExEditResult ExecuteSysExEditor(SysExEditRequest request)
        {
            Form sysExEditor = new frmSysExEditor();
            ((frmSysExEditor)sysExEditor).SetContext(parent.setting, mng);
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
