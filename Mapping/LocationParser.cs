using System;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;


public class LocationParser
{


    private static readonly HashSet<string> StandardAddressKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "house_number", "road", "neighbourhood", "suburb", "city_district",
        "city", "town", "village", "municipality", "county", "state_district",
        "state", "region", "postcode", "country", "country_code"
    };

    public static (string PlaceType, string PlaceName)? GetPoiDetails(string jsonResponse)
    {
        using (JsonDocument doc = JsonDocument.Parse(jsonResponse))
        {

            if (doc.RootElement.TryGetProperty("address", out JsonElement addressElement))
            {
                foreach (JsonProperty prop in addressElement.EnumerateObject())
                {
                    // Return the first key that isn't a standard road/city/country field
                    if (!StandardAddressKeys.Contains(prop.Name))
                    {
                        return (prop.Name, prop.Value.GetString());
                    }
                }
            }

            return null; // Clicked on a generic road/area with no specific POI
        }
    }
    public static void ParseLocation(string jsonResponse)
    {
        using (JsonDocument doc = JsonDocument.Parse(jsonResponse))
        {
            JsonElement root = doc.RootElement;

            if (root.TryGetProperty("address", out JsonElement addressElement) &&
                addressElement.ValueKind == JsonValueKind.Object)
            {
                // LocationIQ orders the address object from most specific (POI type) to broadest (country).
                // The first property is almost always the place category/type (e.g., "museum").
                JsonProperty firstProperty = addressElement.EnumerateObject().FirstOrDefault();

                if (firstProperty.Value.ValueKind != JsonValueKind.Undefined)
                {
                    string placeType = firstProperty.Name;       // Output: "museum"
                    string placeName = firstProperty.Value.GetString(); // Output: "Ormoc City Museum"

                    Console.WriteLine($"Type: {placeType}");
                    Console.WriteLine($"Name: {placeName}");
                }
            }
        }
    }
}

