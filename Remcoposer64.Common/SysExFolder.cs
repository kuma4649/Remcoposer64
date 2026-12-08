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

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            DumpFolder(sb, this, 0);

            return sb.ToString();
        }

        private static void DumpFolder(
            StringBuilder sb,
            SysExFolder folder,
            int depth)
        {
            string indent =
                new string(' ', depth * 2);

            sb.AppendLine(
                $"{indent}[Folder] {folder.Name}");

            foreach (var f in folder.Folders)
            {
                DumpFolder(
                    sb,
                    f,
                    depth + 1);
            }

            foreach (var item in folder.Items)
            {
                sb.AppendLine(
                    $"{indent}  [SysEx] {item.Name}");
            }
        }


    }
}
