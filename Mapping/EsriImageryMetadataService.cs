using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json; // Or Newtonsoft.Json if targeting .NET Framework < 5
using System.Threading.Tasks;
using MapWinGIS;

namespace EarthRangerDatabase.Mapping
{
    public class EsriImageryMetadataService
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        public static string ParseImageryMetadata(string jsonResponse, int currentZoom)
        {
            using (JsonDocument doc = JsonDocument.Parse(jsonResponse))
            {
                if (!doc.RootElement.TryGetProperty("results", out JsonElement results) || results.GetArrayLength() == 0)
                {
                    return "No metadata found";
                }

                string fallbackInfo = null;

                foreach (JsonElement item in results.EnumerateArray())
                {
                    string layerName = item.TryGetProperty("layerName", out JsonElement ln) ? ln.GetString() : "";
                    if (layerName == "Citations") continue; // Skip duplicate citation records

                    if (!item.TryGetProperty("attributes", out JsonElement attrs)) continue;

                    // Check if this layer covers your current MapWinGIS zoom level
                    int minZoom = attrs.TryGetProperty("MinMapLevel", out JsonElement minEl) && int.TryParse(minEl.GetString(), out int minZ) ? minZ : 0;
                    int maxZoom = attrs.TryGetProperty("MaxMapLevel", out JsonElement maxEl) && int.TryParse(maxEl.GetString(), out int maxZ) ? maxZ : 24;

                    string rawDate = attrs.TryGetProperty("DATE (YYYYMMDD)", out JsonElement dEl) ? dEl.GetString() : null;
                    string source = attrs.TryGetProperty("SOURCE", out JsonElement sEl) ? sEl.GetString() : "Esri";
                    string sensor = attrs.TryGetProperty("DESCRIPTION", out JsonElement descEl) ? descEl.GetString() : "";
                    string res = attrs.TryGetProperty("RESOLUTION (M)", out JsonElement resEl) ? resEl.GetString() : "";

                    string formattedDate = "Date N/A";
                    if (!string.IsNullOrEmpty(rawDate) && rawDate != "Null" &&
                        DateTime.TryParseExact(rawDate, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                    {
                        formattedDate = dt.ToString("yyyy-MM-dd");
                    }

                    string summary = $"{formattedDate} | {source} ({sensor}, {res}m)";

                    // Return immediately if it matches the active zoom range
                    if (currentZoom >= minZoom && currentZoom <= maxZoom)
                    {
                        return summary;
                    }

                    // Otherwise keep the first dated record as a fallback (e.g., if zoomed past level 17)
                    if (fallbackInfo == null && formattedDate != "Date N/A")
                    {
                        fallbackInfo = summary;
                    }
                }

                return fallbackInfo ?? "Date unavailable at this zoom";
            }
        }

        /// <summary>
        /// Queries the capture date of the Esri World Imagery tile visible at (lon, lat) for the current map view.
        /// </summary>
        public async Task<string> GetTileCaptureDateAsync(AxMapWinGIS.AxMap axMap, double lon, double lat)
        {
            // 1. Get current map extents in WGS84 (EPSG:4326) to match lon/lat
            Extents ext = axMap.GeographicExtents;
            if (ext == null) return "Unknown";

            // 2. Build the ArcGIS REST identify URL
            // sr=4326 tells the server both the click point and mapExtent are in decimal degrees
            string mapExtent = $"{ext.xMin.ToString(CultureInfo.InvariantCulture)}," +
                               $"{ext.yMin.ToString(CultureInfo.InvariantCulture)}," +
                               $"{ext.xMax.ToString(CultureInfo.InvariantCulture)}," +
                               $"{ext.yMax.ToString(CultureInfo.InvariantCulture)}";

            string geometry = $"{lon.ToString(CultureInfo.InvariantCulture)},{lat.ToString(CultureInfo.InvariantCulture)}";
            string imageDisplay = $"{axMap.Width},{axMap.Height},96";

            //string url = "https://arcgisonline.com" +
            //             $"?f=json" +
            //             $"&geometry={Uri.EscapeDataString(geometry)}" +
            //             $"&geometryType=esriGeometryPoint" +
            //             $"&sr=4326" +
            //             $"&layers=visible" +
            //             $"&tolerance=1" +
            //             $"&mapExtent={Uri.EscapeDataString(mapExtent)}" +
            //             $"&imageDisplay={Uri.EscapeDataString(imageDisplay)}" +
            //             $"&returnGeometry=false";

            var builder = new UriBuilder
            {
                Scheme = "https",
                Host = "services" + ".arcgisonline.com",
                Path = "arcgis/rest/services/World_Imagery/MapServer/identify",
                Query = $"f=json" +
                        $"&geometry={Uri.EscapeDataString(geometry)}" +
                        $"&geometryType=esriGeometryPoint" +
                        $"&sr=4326" +
                        $"&layers=visible" +
                        $"&tolerance=1" +
                        $"&mapExtent={Uri.EscapeDataString(mapExtent)}" +
                        $"&imageDisplay={Uri.EscapeDataString(imageDisplay)}" +
                        $"&returnGeometry=false"
            };
            string url = builder.Uri.ToString();

            try
            {
                //string jsonResponse = await _httpClient.GetStringAsync(url);

                string jsonResponse = await EarthRangerDatabase.Database.Globals.HttpClient.GetStringAsync(url);
                return ParseImageryMetadata(jsonResponse, axMap.CurrentZoom);

                //using (JsonDocument doc = JsonDocument.Parse(jsonResponse))
                //{
                //    if (!doc.RootElement.TryGetProperty("results", out JsonElement results) || results.GetArrayLength() == 0)
                //    {
                //        return "No metadata at this zoom";
                //    }

                //    // Loop through matched footprint layers to find SRC_DATE2
                //    foreach (JsonElement item in results.EnumerateArray())
                //    {
                //        if (item.TryGetProperty("attributes", out JsonElement attrs))
                //        {
                //            if (attrs.TryGetProperty("SRC_DATE2", out JsonElement srcDate2))
                //            {
                //                string rawDate = srcDate2.GetString(); // Typically "YYYYMMDD"
                //                if (DateTime.TryParseExact(rawDate, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                //                {
                //                    string source = attrs.TryGetProperty("NICE_NAME", out JsonElement name) ? name.GetString() : "Esri";
                //                    return $"{parsed:yyyy-MM-dd} ({source})";
                //                }
                //            }
                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {
                return $"Lookup failed: {ex.Message}";
            }

            return "Date unavailable";
        }
    }
}
