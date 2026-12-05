using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.Common
{
    public class SysExFolder
    {
        public string Name { get; set; } = "";

        public List<SysExFolder> Folders { get; set; } = [];

        public List<SysExItem> Items { get; set; } = [];


        public SysExFolder DeepClone()
        {
            return new SysExFolder()
            {
                Name = Name,
                Folders =
                    Folders
                    .Select(a => a.DeepClone())
                    .ToList(),

                Items =
                    Items
                    .Select(a => a.DeepClone())
                    .ToList()
            };
        }
    }
}
