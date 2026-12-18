using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Entities
{
    public class FishingGround
    {
        public int FishingGroundID { get; set; }
        public string FishingGroundName { get; set; }
        public Mapping.Coordinate Coordinate { get; set; }
        public bool DelayedSave { get; set; }
    }
}
