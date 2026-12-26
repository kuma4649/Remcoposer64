namespace Remcoposer64.ProjectData.Events
{
    /// <summary>
    /// XG Para。値の持ち方は Yam Para と同じ (送信時にチェックサムを付けない点だけが違う)
    /// </summary>
    public class MIDIXGParaEvent : MIDIYamahaParaEvent
    {
        public MIDIXGParaEvent()
        {
            Type = MIDIEventType.XGPara;
        }

        public override MIDIEvent Clone()
        {
            var e = new MIDIXGParaEvent();
            e.CopyFrom(this);
            return e;
        }
    }
}
