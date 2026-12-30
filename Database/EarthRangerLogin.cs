using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EarthRangerDatabase.Database
{
    public static class EarthRangerLogin
    {
        private static string _baseUrl = "https://fishrightph.pamdas.org";
        private static string _clientId = "das_web_client";
        public static string UserName { get; set; }
        public static string PassWord { get; set; }

        public static string AccessToken { get; private set; }
        public async static Task ProcessLogin()
        {
            LogInErrorResponse = null;
            try
            {
                // 1. Get the OAuth2 Token
                TokenResponse tokenData = await GetAccessTokenAsync(_baseUrl, UserName, PassWord, _clientId);
                AccessToken = tokenData.AccessToken;
                //Console.WriteLine($"Access Token: {AccessToken}");

                if (tokenData.AccessToken != null)
                {
                    UserProfileText = await GetUserProfileAsync(_baseUrl, tokenData.AccessToken);

                    UserProfile = JsonSerializer.Deserialize<Entities.UserProfileRoot>(
                        UserProfileText,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = false
                        });
                }

                //Console.WriteLine($"API Response:\n{userProfile}");
                LoginSuccess = !string.IsNullOrEmpty(AccessToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
        public static bool LogOut()
        {
            LoginSuccess = false;
            UserName = string.Empty;
            PassWord = string.Empty;
            AccessToken = string.Empty;
            return true;
        }
        public static Entities.UserProfileRoot UserProfile { get; private set; }
        public static string UserProfileText { get; private set; }
        static async Task<TokenResponse> GetAccessTokenAsync(string baseUrl, string username, string password, string clientId)
        {
            var formData = new Dictionary<string, string>
        {
            { "grant_type", "password" },
            { "username", username },
            { "password", password },
            { "client_id", clientId }
        };

            using (var content = new FormUrlEncodedContent(formData))
            {
                HttpResponseMessage response = await Database.Globals.HttpClient.PostAsync($"{baseUrl}/oauth2/token/", content);

                string json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    LogInErrorResponse = JsonSerializer.Deserialize<LoginErrorResponse>(json);
                }

                return JsonSerializer.Deserialize<TokenResponse>(json);
            }
        }


        public static bool LoginSuccess { get; private set; }

        public static LoginErrorResponse LogInErrorResponse { get; private set; }

        static async Task<string> GetUserProfileAsync(string baseUrl, string accessToken)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Get, $"{baseUrl}/api/v1.0/user/me"))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                HttpResponseMessage response = await Database.Globals.HttpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadAsStringAsync();
            }
        }
    }

    public class LoginErrorResponse
    {
        public string error { get; set; }
        public string error_description { get; set; }
    }
    public class TokenResponse
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }

        [JsonPropertyName("refresh_token")]
        public string RefreshToken { get; set; }

        [JsonPropertyName("expires_in")]
        public int ExpiresIn { get; set; }

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; }
    }
}
