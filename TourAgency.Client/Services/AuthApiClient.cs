using System.Net.Http.Json;

namespace TourAgency.Client.Services;

public class AuthApiClient
{
    private readonly HttpClient _http;

    public AuthApiClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<LoginResult> LoginAsync(string username, string password)
    {
        var response = await _http.PostAsJsonAsync("api/auth/login", new LoginRequest(username, password));
        
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<LoginResult>())!;
    }

    public async Task RegisterAsync(RegisterRequest request)
    {
        var response = await _http.PostAsJsonAsync("api/auth/register", request);
        
        response.EnsureSuccessStatusCode();
    }
}

public record LoginRequest(string Username, string Password);

public record LoginResult(int Id, string Token, string Role);

public record RegisterRequest(
    string FirstName,
    string LastName,
    string PersonalId,
    string Email,
    string? Phone,
    string? Address,
    string Username,
    string Password);
