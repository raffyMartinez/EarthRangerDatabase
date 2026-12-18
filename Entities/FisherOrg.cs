using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Entities
{
    public class FisherOrg
    {
        public int FisherOrgID { get; set; }
        public string FisherOrgName { get; set; }
        public string FisherOrgOtherName { get; set; }
        public string FisherOrgLocation { get; set; }
        public string FisherOrgAbbrev { get; set; }
        public bool DelayedSave { get; set; }

        public override string ToString()
        {
            return $"{FisherOrgName}";
        }
    }
}
