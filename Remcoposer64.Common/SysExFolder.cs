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

        public SysExFolder Copy()
        {
            var folder =
                  new SysExFolder()
                  {
                      Name = this.Name
                  };

            foreach (var f in Folders)
            {
                folder.Folders.Add(
                    f.Copy());
            }

            foreach (var item in Items)
            {
                folder.Items.Add(
                    item.Copy());
            }

            return folder;
        }
    }
}
