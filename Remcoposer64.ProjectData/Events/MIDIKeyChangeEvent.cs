namespace Remcoposer64.ProjectData.Events
{
    /// <summary>
    /// KeyChange (調号)。音の高さは変えない
    /// </summary>
    public class MIDIKeyChangeEvent : MIDIEvent
    {
        /// <summary>RCP の値 (0～31)。MidiKeySignature を参照</summary>
        public int KeyValue { get; set; }

        public MIDIKeyChangeEvent()
        {
            Type = MIDIEventType.KeyChange;
            virVal = " "; // 編集モードに入っていることを示すために、virValを空白に設定
        }

        public override MIDIEvent Clone()
        {
            var e = new MIDIKeyChangeEvent();
            e.CopyFrom(this);
            return e;
        }

        public override void CopyFrom(MIDIEvent other)
        {
            base.CopyFrom(other);
            KeyValue = ((MIDIKeyChangeEvent)other).KeyValue;
        }
    }
}
