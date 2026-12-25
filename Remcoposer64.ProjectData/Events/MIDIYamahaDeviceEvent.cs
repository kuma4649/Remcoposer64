using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.ProjectData.Events
{
    public class MIDIYamahaDeviceEvent : MIDIEvent
    {
        public static readonly int GtMin = 0;
        public static readonly int GtMax = 127;

        public static readonly int VelMin = 0;
        public static readonly int VelMax = 127;

        public byte YamahaDev_gt { get; set; }
        public byte YamahaDev_vel { get; set; }
        public byte backupYamahaDev_gt;
        public byte backupYamahaDev_vel;
        public static byte oYamahaDev_gt;
        public static byte oYamahaDev_vel;

        public MIDIYamahaDeviceEvent()
        {
            Type = MIDIEventType.YamahaDevice;
        }

        public override MIDIEvent Clone()
        {
            var e =
                new MIDIYamahaDeviceEvent();

            e.CopyFrom(this);

            return e;
        }

        public override void CopyFrom(MIDIEvent other)
        {
            base.CopyFrom(other);

            var e =
                (MIDIYamahaDeviceEvent)other;

            YamahaDev_gt =
                e.YamahaDev_gt;

            YamahaDev_vel =
                e.YamahaDev_vel;

            backupYamahaDev_gt =
                e.backupYamahaDev_gt;

            backupYamahaDev_vel =
                e.backupYamahaDev_vel;
        }
    }
}
