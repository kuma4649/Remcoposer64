using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.ProjectData.Events
{
    public class MIDIYamahaBaseEvent : MIDIEvent
    {
        public static readonly int GtMin = 0;
        public static readonly int GtMax = 127;

        public static readonly int VelMin = 0;
        public static readonly int VelMax = 127;

        public byte YamahaBase_gt { get; set; }
        public byte YamahaBase_vel { get; set; }
        public byte backupYamahaBase_gt;
        public byte backupYamahaBase_vel;
        public static byte oYamahaBase_gt;
        public static byte oYamahaBase_vel;

        public MIDIYamahaBaseEvent()
        {
            Type = MIDIEventType.YamahaBase;
        }

        public override MIDIEvent Clone()
        {
            var e =
                new MIDIYamahaBaseEvent();

            e.CopyFrom(this);

            return e;
        }

        public override void CopyFrom(MIDIEvent other)
        {
            base.CopyFrom(other);

            var e =
                (MIDIYamahaBaseEvent)other;

            YamahaBase_gt =
                e.YamahaBase_gt;

            YamahaBase_vel =
                e.YamahaBase_vel;

            backupYamahaBase_gt =
                e.backupYamahaBase_gt;

            backupYamahaBase_vel =
                e.backupYamahaBase_vel;
        }
    }
}
