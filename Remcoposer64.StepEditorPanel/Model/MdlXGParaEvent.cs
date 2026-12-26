using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using Remcoposer64.ProjectData.Events;
using Remcoposer64.StepEditorPanel.Events;

namespace Remcoposer64.StepEditorPanelControl.Model
{
    /// <summary>
    /// XG Para。入力・Undo/Redo は Yam Para と共通
    /// </summary>
    public class MdlXGParaEvent : MdlYamahaParaEvent
    {
        public new const string ClipboardStr = "XG Para";
        public override MIDIEventType Type => MIDIEventType.XGPara;

        public MdlXGParaEvent(EventManager parent) : base(parent)
        {
        }

        public override string ToClipboardString(MIDIEvent me)
        {
            MIDIXGParaEvent xe = (MIDIXGParaEvent)me;
            return $"{xe.Meas + 1},{xe.Step + 1}: {ClipboardStr}: {xe.ST}, {xe.YamahaPara_gt}, {xe.YamahaPara_vel}";
        }

        public static new MIDIEvent FromClipboardBody(EventManager parent, int meas, int step, string body)
        {
            var vals = body.Split(',');
            if (vals.Length < 3) return null;
            if (!int.TryParse(vals[0], out int st)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[1], out byte gt)) { WinApi.Beep(); return null; }
            if (!byte.TryParse(vals[2], out byte vel)) { WinApi.Beep(); return null; }

            return new MIDIXGParaEvent()
            {
                Meas = meas,
                Step = step,
                ST = st,
                YamahaPara_gt = gt,
                YamahaPara_vel = vel
            };
        }
    }
}
