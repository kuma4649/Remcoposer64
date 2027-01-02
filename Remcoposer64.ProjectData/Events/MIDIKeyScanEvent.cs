namespace Remcoposer64.ProjectData.Events
{
    /// <summary>
    /// KeyScan。演奏中のキー操作を指定する (MIDI は出力しない)
    /// </summary>
    public class MIDIKeyScanEvent : MIDIEvent
    {
        /// <summary>操作の番号 (RCP の GT)</summary>
        public int KeyCode { get; set; }

        public MIDIKeyScanEvent()
        {
            Type = MIDIEventType.KeyScan;
            virVal = " "; // 編集モードに入っていることを示すために、virValを空白に設定
        }

        public override MIDIEvent Clone()
        {
            var e = new MIDIKeyScanEvent();
            e.CopyFrom(this);
            return e;
        }

        public override void CopyFrom(MIDIEvent other)
        {
            base.CopyFrom(other);
            KeyCode = ((MIDIKeyScanEvent)other).KeyCode;
        }

        /// <summary>操作の番号の意味 (rcm2smf の表を参考にしている。ミュートはコマンドのあるトラックが対象)</summary>
        public static string GetActionName(int keyCode)
        {
            return keyCode switch
            {
                12 => "Suspend",
                18 => "Bias Up",
                23 => "Stop",
                32 => "Main",
                >= 33 and <= 40 => $"Track {keyCode - 22}",
                48 => "Track 10",
                >= 49 and <= 57 => $"Track {keyCode - 48}",
                61 => "Mute",
                _ => ""
            };
        }
    }
}
