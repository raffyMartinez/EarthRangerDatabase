using System;
using System.Collections.Generic;
using System.Text;

namespace EarthRangerDatabase.Entities
{
    public class SpeciesCatch
    {
        public ER_monitoring_event Parent { get; set; }
        public string SpeciesName { get; set; }
        public double? CatchWeightKg { get; set; }

        public int Sequence { get; set; }
        public Guid ID { get; set; }

        public bool DelayedSave { get; set; }
    }
}
