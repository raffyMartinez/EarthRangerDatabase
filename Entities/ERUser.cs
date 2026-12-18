using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Entities
{
    public class ERUser
    {
        public bool DelayedSave { get; set; }
        public string Username { get; set; }
        public DateTime Date_joined { get; set; }
        public string ID { get; set; }
        public bool Is_active { get; set; }
        public DateTime? Last_login { get; set; }
        public bool IsFisher { get; set; }
        public FisherOrg FisherOrg { get; set; }
    }
}
