using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.ProjectData.DTO
{
    public class MIDIYamahaParaEventDto : MIDIEventDto
    {
        public byte YamahaPara_gt { get; set; }
        public byte YamahaPara_vel { get; set; }
    }

}
