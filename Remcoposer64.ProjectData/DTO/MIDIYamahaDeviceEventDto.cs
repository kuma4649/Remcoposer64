using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.ProjectData.DTO
{
    public class MIDIYamahaDeviceEventDto : MIDIEventDto
    {
        public byte YamahaDev_gt { get; set; }
        public byte YamahaDev_vel { get; set; }
    }

}
