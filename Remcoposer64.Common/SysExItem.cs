using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.Common
{
    public class SysExItem
    {
        public SysExItem()
        {
        }

        public string Name { get; set; } = "";
        public string HexString { get; set; } = "";

        public byte[] Data;

        public SysExItem DeepClone()
        {
            return new SysExItem()
            {
                Name = this.Name,
                HexString = this.HexString,
                Data = this.Data == null
                    ? []
                    : (byte[])this.Data.Clone()
            };
        }
        
        public override string ToString()
        {
            return $"[SysEx] {Name}";
        }
    }
}
