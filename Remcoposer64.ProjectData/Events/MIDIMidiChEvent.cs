namespace Remcoposer64.ProjectData.Events
{
    /// <summary>
    /// MIDI CH。ChannelNumber にチャンネル番号を持つ (0:出力なし、1～16:ポートA、17～32:ポートB)
    /// </summary>
    public class MIDIMidiChEvent : MIDIEvent
    {
        public int ChannelNumber { get; set; } = 0;
        public int backupChannelNumber;

        public MIDIMidiChEvent()
        {
            Type = MIDIEventType.MIDICh;
            virVal = " "; // 編集モードに入っていることを示すために、virValを空白に設定
        }

        public override MIDIEvent Clone()
        {
            var e = new MIDIMidiChEvent();
            e.CopyFrom(this);
            return e;
        }

        public override void CopyFrom(MIDIEvent other)
        {
            base.CopyFrom(other);

            var e = (MIDIMidiChEvent)other;
            ChannelNumber = e.ChannelNumber;
            backupChannelNumber = e.backupChannelNumber;
        }
    }
}
