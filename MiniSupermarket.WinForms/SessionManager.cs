using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;
        public static string CurrentUsername { get; set; } = string.Empty;

        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentRole = string.Empty;
            CurrentUsername = string.Empty;
        }
    }

    public static class ApiClientService
    {
        public const string ApiBaseAddress = "https://localhost:7163/api/";

        public static HttpClient CreateClient(bool authenticated = true)
        {
            var client = new HttpClient { BaseAddress = new Uri(ApiBaseAddress) };
            if (authenticated && !string.IsNullOrWhiteSpace(SessionManager.JwtToken))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            return client;
        }

        public static async Task<bool> LoginAsync(string username, string password)
        {
            using var client = CreateClient(authenticated: false);
            var response = await client.PostAsJsonAsync("auth/login", new { Username = username, Password = password });
            if (!response.IsSuccessStatusCode) return false;

            var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (result is null || string.IsNullOrWhiteSpace(result.Token) || string.IsNullOrWhiteSpace(result.Role))
                return false;

            SessionManager.JwtToken = result.Token;
            SessionManager.CurrentRole = result.Role;
            SessionManager.CurrentUsername = username;
            return true;
        }

        private sealed class LoginResponse
        {
            public string Token { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
        }
    }
}
