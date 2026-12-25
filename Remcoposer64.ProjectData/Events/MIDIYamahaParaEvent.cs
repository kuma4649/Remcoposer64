using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.ProjectData.Events
{
    public class MIDIYamahaParaEvent : MIDIEvent
    {
        public static readonly int GtMin = 0;
        public static readonly int GtMax = 127;

        public static readonly int VelMin = 0;
        public static readonly int VelMax = 127;

        public byte YamahaPara_gt { get; set; }
        public byte YamahaPara_vel { get; set; }
        public byte backupYamahaPara_gt;
        public byte backupYamahaPara_vel;
        public static byte oYamahaPara_gt;
        public static byte oYamahaPara_vel;

        public MIDIYamahaParaEvent()
        {
            Type = MIDIEventType.YamahaPara;
        }

        public override MIDIEvent Clone()
        {
            var e =
                new MIDIYamahaParaEvent();

            e.CopyFrom(this);

            return e;
        }

        public override void CopyFrom(MIDIEvent other)
        {
            base.CopyFrom(other);

            var e =
                (MIDIYamahaParaEvent)other;

            YamahaPara_gt =
                e.YamahaPara_gt;

            YamahaPara_vel =
                e.YamahaPara_vel;

            backupYamahaPara_gt =
                e.backupYamahaPara_gt;

            backupYamahaPara_vel =
                e.backupYamahaPara_vel;
        }
    }
}
