using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Entities
{
    public class LocationDetails
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; }
        public string DisplayName { get; set; }
        public string Category { get; set; }
        public string Type { get; set; }
        public string Name { get; set; }
        public string Road { get; set; }
        public string BarangayOrSuburb { get; set; }
        public string CityOrMunicipality { get; set; }
        public string ProvinceOrState { get; set; }
        public string Country { get; set; }
    }
}
