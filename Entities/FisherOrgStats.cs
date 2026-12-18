using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Entities
{
    public class FisherOrgStats
    {
        public string OrgName { get; set; }
        public int ReturnedToday { get; set; }
        public int TotalBoatsOut { get; set; }
        public int BoatsSoonToReturn { get; set; }
        public int BoatsOverdue { get; set; }
        public int OtherBoatsOut { get; set; }
        public int IUUFEvents { get; set; }

        public int MalignEvents { get; set; }

        public double TotalCatch { get; set; }
    }
}
