using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    /// <summary>
    /// Bank PrgL。入力・Undo/Redo は Bank Prg と共通
    /// </summary>
    public class MdlBankProgramLEvent : MdlBankProgramEvent
    {
        public new const string ClipboardStr = "Bank PgL";
        public override MIDIEventType Type => MIDIEventType.BankProgramL;

        public MdlBankProgramLEvent(EventManager parent) : base(parent)
        {
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIBankProgramLEvent bp = (MIDIBankProgramLEvent)me;
            return $"{bp.Meas + 1},{bp.Step + 1}: {ClipboardStr}: {bp.ST}, {bp.ControlChange}, {bp.ProgramNumber}";
        }

        public static new MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 3) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[1], out byte cc)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[2], out byte prg)) { WinApi.Beep(); return null; }

            return new MIDIBankProgramLEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                ControlChange = cc,
                ProgramNumber = prg
            };
        }
    }
}
