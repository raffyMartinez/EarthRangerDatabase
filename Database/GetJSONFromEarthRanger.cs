using System;
using System.Collections.Generic;
//using System.Drawing.Text;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
//using System.Text.Json.Serialization;
using System.Threading.Tasks;
using EarthRangerDatabase.Entities;

namespace EarthRangerDatabase.Database
{


    public static class GetJSONFromEarthRanger
    {
        //private const string ApiUrl = "https://your-domain.pamdas.org/api/v1.0";
        private const string ApiUrl = "https://fishrightph.pamdas.org/api/v1.0";
        private const string Token = "QyeU6267WYUhnHKE4hA7SgE3TZypNUNyUH77LtB7";
        private static FR_ER_Events_Root _fr_er_events_root = new FR_ER_Events_Root();
        private static int _page = 0;

        private static string _json;
        public static async Task Main()
        {
            try
            {
                var data = await ListEventsAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        //static async Task<FR_ER_Events_Root> ListEventsAsyncEx()
        //{
        //    return null;
        //}

        static async Task<FR_ER_Events_Root> ListEventsAsync()
        {
            bool isNew = true;

            //using (var client = new HttpClient())
            using (var client = Globals.HttpClient)
            {
                // Authorization header
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", EarthRangerLogin.AccessToken);

                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));



                var queryParameters = new List<string>
            {
                "page_size=200",
                "event_category=monitoring",
                "include_notes=true"
            };

                if (Globals.ER_monitoring_event_VM.Count > 0)
                {
                    DateTime maxUpdatedTime = ((DateTime)Globals.ER_monitoring_event_VM.MaxUpdatedTime()).AddDays(-2).Date;
                    string maxUpdatedTimeString = maxUpdatedTime.ToString("yyyy-MM-ddTHH:mm:ss.fff-07:00");
                    queryParameters.Add($"updated_since={maxUpdatedTimeString}");
                    isNew = false;
                }

                var url =
                    $"{ApiUrl}/activity/events?" +
                    string.Join("&", queryParameters);

                var nextPage = await ProcessJson(url, client, isNew);
                while (nextPage != null)
                {
                    if (nextPage != "finished")
                    {
                        nextPage = await ProcessJson(nextPage, client, isNew);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Finished reading all pages");
                        return _fr_er_events_root;
                    }
                }
            }
            // url to get event types
            //https://fishrightph.pamdas.org/api/v2.0/activity/eventtypes?format=json






            return null;
        }
        private static HashSet<string> _urls = new HashSet<string>();
        private static async Task<string> ProcessJson(string url, HttpClient client, bool isNew)
        {
            _urls.Add(url);

            using (var response = await client.GetAsync(url))
            {
                response.EnsureSuccessStatusCode();
                _json = DatabaseUtilitites.ReplaceStringsInJson(await response.Content.ReadAsStringAsync());
            }
            _page++;
            System.Diagnostics.Debug.WriteLine($"start reading page {_page}");

            try
            {
                _fr_er_events_root = JsonSerializer.Deserialize<FR_ER_Events_Root>(
                    _json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = false
                    });
            }
            catch (Exception ex)
            {
                if (ex.InnerException.Message != "Either the JSON value is not in a supported format, or is out of bounds for an Int32.")
                {
                    Logger.Log(ex);
                }
                else
                {

                }
            }

            if (_fr_er_events_root == null)
            {
                throw new Exception("Unable to deserialize API response.");
            }
            else
            {
                Logger.Log($"New JSON in EarthRanger contains at least {_fr_er_events_root.data.count} records");
            }

            AddEventToVM.AddEventResultToVM(_fr_er_events_root.data.results, isNew);

            // Check for more pages
            if (!string.IsNullOrEmpty(_fr_er_events_root.data.next))
            {
                return _fr_er_events_root.data.next;
            }
            else
            {
                if (ER_monitoring_event_view_model.HasCSV)
                {
                    if (Globals.ER_monitoring_event_VM.MakeFishingTripsFromDepartureAndReturnEvents())
                    {

                        AddBulkToDatabase.AddBulk(forUsersOnly: null);

                    }

                }
                return "finished";
            }
        }
    }
}

