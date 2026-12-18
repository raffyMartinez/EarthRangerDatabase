using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using EarthRangerDatabase.Database;

namespace GeoNamesReverseGeocoder
{
    public class GeoNamesResult
    {
        public string Name { get; set; }
        public string ToponymName { get; set; }
        public string CountryCode { get; set; }
        public string CountryName { get; set; }
        public string AdminName1 { get; set; }
        public string FeatureClassName { get; set; }
        public string FeatureCodeName { get; set; }
        public string DistanceKm { get; set; }
        public string HierarchySummary { get; set; }
    }

    public class GeoNamesClient
    {
        //private static readonly HttpClient _httpClient = new HttpClient
        //{
        //    Timeout = TimeSpan.FromSeconds(15)
        //};

        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly string _username;

        public GeoNamesClient(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("A registered GeoNames username is required.", nameof(username));

            _username = username;
        }

        /// <summary>
        /// Calls findNearbyJSON and parses the response using System.Text.Json.
        /// </summary>
        public async Task<GeoNamesResult> FindNearbyFeatureAsync(double latitude, double longitude, double radiusKm = 10)
        {
            string latStr = latitude.ToString(CultureInfo.InvariantCulture);
            string lngStr = longitude.ToString(CultureInfo.InvariantCulture);
            string radStr = radiusKm.ToString(CultureInfo.InvariantCulture);

            //string url = $"http://geonames.org?lat={latStr}&lng={lngStr}&radius={radStr}&maxRows=1&style=FULL&username={Uri.EscapeDataString(_username)}";
            string url = $"http://secure.geonames.org/findNearbyJSON?lat={latStr}&lng={lngStr}&radius={radStr}&maxRows=1&style=FULL&username={Uri.EscapeDataString(_username)}";

            string json = await Globals.HttpClient.GetStringAsync(url).ConfigureAwait(false);
            CheckJsonError(json);

            var response = JsonSerializer.Deserialize<FindNearbyJsonResponse>(json, _jsonOptions);
            var item = response?.Geonames?.FirstOrDefault();

            if (item == null)
                return null;

            return new GeoNamesResult
            {
                Name = item.Name,
                ToponymName = item.ToponymName,
                CountryCode = item.CountryCode,
                CountryName = item.CountryName,
                AdminName1 = item.AdminName1,
                FeatureClassName = item.FclName,
                FeatureCodeName = item.FcodeName,
                DistanceKm = item.Distance
            };
        }

        /// <summary>
        /// Calls extendedFindNearby (XML-only endpoint) for full administrative hierarchy or ocean/sea names.
        /// </summary>
        public async Task<GeoNamesResult> ExtendedFindNearbyAsync(double latitude, double longitude)
        {
            string latStr = latitude.ToString(CultureInfo.InvariantCulture);
            string lngStr = longitude.ToString(CultureInfo.InvariantCulture);

            string url = $"http://geonames.org{latStr}&lng={lngStr}&username={Uri.EscapeDataString(_username)}";

            string xmlString = await Globals.HttpClient.GetStringAsync(url).ConfigureAwait(false);
            XDocument doc = XDocument.Parse(xmlString);

            var status = doc.Root?.Element("status");
            if (status != null)
            {
                string msg = status.Attribute("message")?.Value ?? "Unknown GeoNames error";
                throw new Exception($"GeoNames API Error: {msg}");
            }

            var ocean = doc.Root?.Element("ocean");
            if (ocean != null)
            {
                string oceanName = ocean.Element("name")?.Value;
                return new GeoNamesResult
                {
                    Name = oceanName,
                    FeatureClassName = "Ocean / Sea",
                    HierarchySummary = oceanName
                };
            }

            var geonames = doc.Root?.Elements("geoname").ToList();
            if (geonames != null && geonames.Count > 0)
            {
                var specific = geonames.Last();
                var names = geonames
                    .Select(g => g.Element("name")?.Value)
                    .Where(n => !string.IsNullOrWhiteSpace(n))
                    .Skip(1);

                return new GeoNamesResult
                {
                    Name = specific.Element("name")?.Value,
                    ToponymName = specific.Element("toponymName")?.Value,
                    CountryCode = specific.Element("countryCode")?.Value,
                    CountryName = specific.Element("countryName")?.Value,
                    AdminName1 = specific.Element("adminName1")?.Value,
                    FeatureCodeName = specific.Element("fcodeName")?.Value,
                    HierarchySummary = string.Join(" > ", names)
                };
            }

            return null;
        }

        private static void CheckJsonError(string json)
        {
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                if (doc.RootElement.TryGetProperty("status", out JsonElement statusElement))
                {
                    string message = statusElement.TryGetProperty("message", out JsonElement msgProp)
                        ? msgProp.GetString()
                        : "Unknown error";
                    int code = statusElement.TryGetProperty("value", out JsonElement valProp)
                        ? valProp.GetInt32()
                        : -1;

                    throw new Exception($"GeoNames API Error ({code}): {message}");
                }
            }
        }

        #region JSON Models

        private class FindNearbyJsonResponse
        {
            public List<GeonameItem> Geonames { get; set; }
        }

        private class GeonameItem
        {
            public string Name { get; set; }
            public string ToponymName { get; set; }
            public string CountryCode { get; set; }
            public string CountryName { get; set; }
            public string AdminName1 { get; set; }
            public string FclName { get; set; }
            public string FcodeName { get; set; }
            public string Distance { get; set; }
        }

        #endregion
    }
}
