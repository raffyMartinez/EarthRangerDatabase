using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Entities
{
    public class ER_EventUpdate
    {
        public override string ToString()
        {
            return $"Update type:{UpdateType} - Time:{UpdateTime} - Message:{UpdateMessage}";
        }
        public string UpdateType { get; set; }
        public string UpdateMessage { get; set; }
        public string UpdateText { get; set; }
        public DateTime UpdateTime { get; set; }
        public string UpdateUser { get; set; }
        public ER_monitoring_event Parent { get; set; }
        public string UpdateMessageCleaned
        {
            get
            {
                return UpdateMessage.Replace("â†’", "->").Replace("Â°","°");
            }
        }
        public Guid ID { get; set; }
    }
}
