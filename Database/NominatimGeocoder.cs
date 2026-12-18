using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using EarthRangerDatabase.Entities;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Database
{
    public static class NominatimGeocoder
    {
        // Reuse a single HttpClient across the lifetime of the app
        //private static readonly HttpClient _httpClient = new HttpClient();
        private static readonly SemaphoreSlim _rateLimitLock = new SemaphoreSlim(1, 1);
        private static DateTime _lastRequestUtc = DateTime.MinValue;

        static NominatimGeocoder()
        {
            // Replace with your app's name and your actual email address
            Globals.HttpClient.DefaultRequestHeaders.UserAgent.ParseAdd("FishRightIUUMapping/1.0 (raffy.martinez@gmail.com)");
            Globals.HttpClient.Timeout = TimeSpan.FromSeconds(10);
        }

        /// <summary>
        /// Reverse geocodes a latitude/longitude coordinate using OpenStreetMap Nominatim.
        /// Automatically enforces Nominatim's 1-request-per-second usage policy.
        /// </summary>
        public static async Task<LocationDetails> ReverseGeocodeAsync(double lat, double lon, int zoom = 18)
        {
            await _rateLimitLock.WaitAsync();
            try
            {
                // Enforce at least 1.1 seconds between requests to stay safely under 1 req/sec
                TimeSpan elapsed = DateTime.UtcNow - _lastRequestUtc;
                if (elapsed.TotalMilliseconds < 1100)
                {
                    await Task.Delay(1100 - (int)elapsed.TotalMilliseconds);
                }

                // Use InvariantCulture so decimal points are always '.' regardless of Windows region settings
                string latStr = lat.ToString(CultureInfo.InvariantCulture);
                string lonStr = lon.ToString(CultureInfo.InvariantCulture);
                string url = $"https://openstreetmap.org/reverse?lat={latStr}&lon={lonStr}&zoom={zoom}&addressdetails=1";

                _lastRequestUtc = DateTime.UtcNow;

                using (HttpResponseMessage response = await Globals.HttpClient.GetAsync(url))
                {
                    string json = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return new LocationDetails
                        {
                            Success = false,
                            ErrorMessage = $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}"
                        };
                    }


                    return ParseResponse(json);
                }
            }
            catch (Exception ex)
            {
                return new LocationDetails
                {
                    Success = false,
                    ErrorMessage = ex.Message
                };
            }
            finally
            {
                _rateLimitLock.Release();
            }
        }

        private static LocationDetails ParseResponse(string json)
        {
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                JsonElement root = doc.RootElement;

                // Nominatim returns { "error": "Unable to geocode" } for open ocean or unmapped areas
                if (root.TryGetProperty("error", out JsonElement errorProp))
                {
                    return new LocationDetails
                    {
                        Success = false,
                        ErrorMessage = errorProp.GetString()
                    };
                }

                var result = new LocationDetails
                {
                    Success = true,
                    DisplayName = GetStringOrNull(root, "display_name"),
                    Category = GetStringOrNull(root, "category"),
                    Type = GetStringOrNull(root, "type"),
                    Name = GetStringOrNull(root, "name")
                };

                if (root.TryGetProperty("address", out JsonElement addr))
                {
                    result.Road = GetStringOrNull(addr, "road");

                    // Check common OSM tags for barangay / neighborhood / village
                    result.BarangayOrSuburb = GetFirstAvailable(addr, "quarter", "suburb", "neighbourhood", "village", "hamlet");

                    // Check common OSM tags for city / municipality
                    result.CityOrMunicipality = GetFirstAvailable(addr, "city", "town", "municipality");

                    result.ProvinceOrState = GetFirstAvailable(addr, "province", "state", "region");
                    result.Country = GetStringOrNull(addr, "country");
                }

                return result;
            }
        }

        private static string GetStringOrNull(JsonElement element, string propertyName)
        {
            return element.TryGetProperty(propertyName, out JsonElement prop) && prop.ValueKind == JsonValueKind.String
                ? prop.GetString()
                : null;
        }

        private static string GetFirstAvailable(JsonElement element, params string[] keys)
        {
            foreach (string key in keys)
            {
                string val = GetStringOrNull(element, key);
                if (!string.IsNullOrEmpty(val))
                    return val;
            }
            return null;
        }
    }

}
