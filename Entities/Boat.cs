using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Entities
{
    public class Boat
    {
        public int BoatID { get; set; }
        public string BoatName { get; set; }
        public bool DelayedSave { get; set; }
        public FisherOrg FisherOrg { get; set; }
    }
}
