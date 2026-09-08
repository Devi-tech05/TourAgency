using System.Net.Http.Json;
using TourAgency.Contracts.Responses.Users;

namespace TourAgency.Client.Services
{
    public class UserApiClient
    {
        private readonly HttpClient _http;

        public UserApiClient(HttpClient http)
        {
            _http = http;
        }

        public async Task<UserProfileResponse?> GetMyProfileAsync()
        {
            var response = await _http.GetAsync("api/users/me");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content.ReadFromJsonAsync<UserProfileResponse>();
        }
    }
}
