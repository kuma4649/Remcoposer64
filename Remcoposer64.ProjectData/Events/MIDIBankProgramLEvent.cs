namespace Remcoposer64.ProjectData.Events
{
    /// <summary>
    /// Bank PrgL。値の持ち方は Bank Prg と同じ (バンク番号を LSB として送る点が違う)
    /// </summary>
    public class MIDIBankProgramLEvent : MIDIBankProgramEvent
    {
        public MIDIBankProgramLEvent()
        {
            Type = MIDIEventType.BankProgramL;
        }

        public override MIDIEvent Clone()
        {
            var e = new MIDIBankProgramLEvent();
            e.CopyFrom(this);
            return e;
        }
    }
}
