using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace EarthRangerDatabase.Database
{
    public static class Mapwingisocx_version
    {
        public static string GetMapWinGisOcxPath()
        {
            // Get the CLSID of the MapWinGIS Map COM object
            Type mapType = Type.GetTypeFromProgID("MapWinGIS.Map");
            if (mapType == null) return "MapWinGIS is not registered.";

            string clsid = mapType.GUID.ToString("B").ToUpper();

            // Check 64-bit / native view first, then 32-bit (WOW6432Node)
            string[] registryPaths = {
                    $@"CLSID\{clsid}\InprocServer32",
                    $@"WOW6432Node\CLSID\{clsid}\InprocServer32"
                                    };

            foreach (string path in registryPaths)
            {
                using (RegistryKey key = Registry.ClassesRoot.OpenSubKey(path))
                {
                    if (key != null)
                    {
                        return key.GetValue("")?.ToString(); // Returns the full .ocx path
                    }
                }
            }

            return "OCX path not found in registry.";
        }
    }
}
