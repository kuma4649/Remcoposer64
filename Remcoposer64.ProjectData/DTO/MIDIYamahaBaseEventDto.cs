using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.ProjectData.DTO
{
    public class MIDIYamahaBaseEventDto : MIDIEventDto
    {
        public byte YamahaBase_gt { get; set; }
        public byte YamahaBase_vel { get; set; }
    }

}
