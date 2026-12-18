using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using CsvHelper;
using System.Globalization;
using System.Text.Json;
using System.Net.Http.Headers;
using CsvHelper.Configuration.Attributes;

namespace EarthRangerDatabase.Database
{
    class ERUserMngt
    {
    }
    public class UserCsvRecord
    {
        [Name("Username")]
        public string Username { get; set; }

        [Name("Password")]
        public string Password { get; set; }

        // Optional fields often required by EarthRanger user creation
        //[Name("Email")]
        //public string Email { get; set; }
    }
    public class EarthRangerUserProvisioner
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl;
        private readonly string _adminAccessToken;



        // Specified Permission Set GUIDs
        private static readonly List<string> TargetPermissionSetGuids = new List<string>
    {
        "c638e86c-7bd4-42cd-beb7-88f1703e7b2a", // FR Reporters
        "b6a21a9b-604c-44f5-ab35-d9d85b734eff"  // Patrol Permissions - No Delete
    };

        public EarthRangerUserProvisioner(HttpClient httpClient, string apiBaseUrl, string adminAccessToken)
        {
            _httpClient = httpClient;
            _apiBaseUrl = apiBaseUrl.TrimEnd('/');
            _adminAccessToken = adminAccessToken;
        }

        /// <summary>
        /// Reads users from a CSV file and provisions them into EarthRanger.
        /// </summary>
        public async Task ProvisionUsersFromCsvAsync(string csvFilePath)
        {
            if (!File.Exists(csvFilePath))
            {
                throw new FileNotFoundException($"The CSV file was not found at: {csvFilePath}");
            }

            using (var reader = new StreamReader(csvFilePath))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {

                    var records = csv.GetRecords<UserCsvRecord>();

                    foreach (var record in records)
                    {
                        try
                        {
                            Console.WriteLine($"Processing user: {record.Username}...");
                            await CreateEarthRangerUserAsync(record);
                            Console.WriteLine($"Successfully provisioned: {record.Username}\n");
                        }
                        catch (Exception ex)
                        {
                            Console.Error.WriteLine($"Failed to provision user {record.Username}: {ex.Message}\n");
                        }
                    }
                }
            }
        }

        private async Task CreateEarthRangerUserAsync(UserCsvRecord record)
        {
            // 1. Construct the payload for EarthRanger user creation
            // EarthRanger user endpoints typically expect fields like username, password, email, and permission sets.
            var userPayload = new
            {
                username = record.Username,
                password = record.Password,
                //email = string.IsNullOrEmpty(record.Email) ? $"{record.Username}@example.com" : record.Email,
                permission_sets = TargetPermissionSetGuids
            };

            var jsonContent = JsonSerializer.Serialize(userPayload);
            var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            // Set up authorized request headers
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _adminAccessToken);

            // Endpoint for users in EarthRanger API (adjust if your deployment uses a custom path prefix)
            string requestUrl = $"{_apiBaseUrl}/api/v1.0/user/";

            HttpResponseMessage response = await _httpClient.PostAsync(requestUrl, httpContent);

            if (!response.IsSuccessStatusCode)
            {
                string errorResponse = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"API Error ({response.StatusCode}): {errorResponse}");
            }
        }
    }
}
