using System.Net.Http.Json;
using TourAgency.Contracts.Requests.Users;
using TourAgency.Contracts.Responses.Users;

namespace TourAgency.Client.Services;

public class AuthApiClient
{
    private readonly HttpClient _http;

    public AuthApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<LoginResponse> LoginAsync(string username, string password)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", new LoginRequest { Username = username, Password = password });

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
    }

    public async Task LogoutAsync()
    {
        await _http.PostAsync("api/auth/logout", null);
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", request);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(string.IsNullOrWhiteSpace(message) ? "Registration failed." : message);
        }
    }

    public async Task<LoginResponse?> GetCurrentUserAsync()
    {
        var responce = await _http.GetAsync("api/auth/me");
        if(!responce.IsSuccessStatusCode)
        {
            return null;
        }

        return (await responce.Content.ReadFromJsonAsync<LoginResponse>());
    }
}
