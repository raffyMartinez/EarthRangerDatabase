using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MapWinGIS;

namespace EarthRangerDatabase.Entities
{
    public class NamedExtent
    {
        public bool AutoDefined { get; set; } = false;
        public string ExtentName { get; set; }
        public int NamedExtentID { get; set; }
        public MapWinGIS.Extents Extents { get; set; }

        public bool DelayedSave { get; set; }
    }
}
