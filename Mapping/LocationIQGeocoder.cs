using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using EarthRangerDatabase.Entities;
using EarthRangerDatabase.Database;

public static class LocationIQGeocoder
{
    //private static readonly HttpClient _httpClient = new HttpClient();
    private static readonly SemaphoreSlim _rateLimitLock = new SemaphoreSlim(1, 1);
    private static DateTime _lastRequestUtc = DateTime.MinValue;

    // Paste your LocationIQ Access Token here (or load it from user settings)
    private const string ApiKey = "pk.27691505f9d829464cb4f894d7c82fef";

    public static async Task<LocationDetails> ReverseGeocodeAsync(double lat, double lon, int zoom = 18)
    {
        await _rateLimitLock.WaitAsync();
        try
        {
            // Free tier allows 2 req/sec (500ms); 600ms keeps you safely under the limit
            TimeSpan elapsed = DateTime.UtcNow - _lastRequestUtc;
            if (elapsed.TotalMilliseconds < 600)
            {
                await Task.Delay(600 - (int)elapsed.TotalMilliseconds);
            }

            string latStr = lat.ToString(CultureInfo.InvariantCulture);
            string lonStr = lon.ToString(CultureInfo.InvariantCulture);

            // Note: &oceans=1 returns sea/ocean names when clicking on water
            string url = $"https://us1.locationiq.com/v1/reverse?key={ApiKey}&lat={latStr}&lon={lonStr}&zoom={zoom}&addressdetails=1&oceans=1&format=json";

            _lastRequestUtc = DateTime.UtcNow;

            using (HttpResponseMessage response = await Globals.HttpClient.GetAsync(url))
            {
                string json = await response.Content.ReadAsStringAsync();


                if (!response.IsSuccessStatusCode)
                {
                    return new LocationDetails
                    {
                        Success = false,
                        ErrorMessage = $"HTTP {(int)response.StatusCode}: {json}"
                    };
                }

                var poiDetail= LocationParser.GetPoiDetails(json);
                return ParseResponse(json);
            }
        }
        catch (Exception ex)
        {
            return new LocationDetails { Success = false, ErrorMessage = ex.Message };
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

            if (root.TryGetProperty("error", out JsonElement errorProp))
            {
                return new LocationDetails { Success = false, ErrorMessage = errorProp.GetString() };
            }

            var result = new LocationDetails
            {
                Success = true,
                DisplayName = GetStringOrNull(root, "display_name"),
                // LocationIQ uses "class" (while Nominatim jsonv2 uses "category")
                Category = GetFirstAvailable(root, "class", "category"),
                Type = GetStringOrNull(root, "type"),
                Name = GetStringOrNull(root, "name")
            };

            if (root.TryGetProperty("address", out JsonElement addr))
            {
                result.Road = GetStringOrNull(addr, "road");
                result.BarangayOrSuburb = GetFirstAvailable(addr, "quarter", "suburb", "neighbourhood", "village", "hamlet");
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
