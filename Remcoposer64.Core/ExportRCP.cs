using Remcoposer64.Common;
using Remcoposer64.ProjectData;
using System;
using System.Collections.Generic;
using System.Text;

namespace Remcoposer64.Core
{
    public class ExportRCP : Exporter
    {
        private string fileName;

        /// <summary>
        /// 0 : rcp
        /// 1 : g36
        /// </summary>
        private int fileType;

        private Setting setting;
        private MIDIProject currentProject;

        public ExportRCP(string fileName, int v, Setting setting, MIDIProject currentProject)
        {
            this.fileName = fileName;
            this.fileType = v;
            this.setting = setting;
            this.currentProject = currentProject;
        }

        public override bool Save()
        {
            return base.Save();
        }
    }
}
