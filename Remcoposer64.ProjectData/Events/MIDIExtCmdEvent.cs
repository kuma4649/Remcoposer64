namespace Remcoposer64.ProjectData.Events
{
    /// <summary>
    /// 外部コマンド (RCP の 0x99)。MIDI は出力しない
    /// </summary>
    public class MIDIExtCmdEvent : MIDIEvent
    {
        /// <summary>種類 (RCP の GT)。0:MCI 1:RUN</summary>
        public int Kind { get; set; }

        /// <summary>コマンド文字列</summary>
        public string Command { get; set; } = "";

        public MIDIExtCmdEvent()
        {
            Type = MIDIEventType.OutSideProc;
            virVal = " "; // 編集モードに入っていることを示すために、virValを空白に設定
        }

        public override MIDIEvent Clone()
        {
            var e = new MIDIExtCmdEvent();
            e.CopyFrom(this);
            return e;
        }

        public override void CopyFrom(MIDIEvent other)
        {
            base.CopyFrom(other);
            Kind = ((MIDIExtCmdEvent)other).Kind;
            Command = ((MIDIExtCmdEvent)other).Command;
        }

        public static string GetKindName(int kind)
        {
            return kind switch
            {
                0 => "MCI",
                1 => "RUN",
                _ => "???"
            };
        }
    }
}
