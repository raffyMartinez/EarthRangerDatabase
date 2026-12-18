using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Mapping
{
    public class MappingWindowStateEventArg:EventArgs
    {
        public MappingWindowStateEventArg(bool isOpen)
        {
            MappingWindowIsOpen = isOpen;
        }
        public bool MappingWindowIsOpen { get; set; }
    }
}
