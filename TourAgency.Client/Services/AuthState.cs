using Microsoft.AspNetCore.Components.Routing;
using Microsoft.JSInterop;
using System.Security.Claims;

namespace TourAgency.Client.Services;

public class AuthState
{
    private readonly AuthApiClient _api;

    public int Id { get; private set; }
    public string? Username { get; private set; }
    public string? Role { get; private set; }
    public string? FirstName { get; private set; }

    public event Action? Changed;

    public AuthState(AuthApiClient api) => _api = api;

    public async Task InitializeAsync()
    {
        var result = await _api.GetCurrentUserAsync();
        if (result is null) return;

        Id = result.Id;
        Username = result.Username;
        Role = result.Role;
        FirstName = result.FirstName;
        Changed?.Invoke();
    }

    public void SetSession(int id, string username, string role, string firstName)
    {
        Id = id;
        Username = username;
        Role = role;
        FirstName = firstName;
        Changed?.Invoke();
    }

    public async Task Clear()
    {
        await _api.LogoutAsync();
        Id = 0;
        Username = null;
        Role = null;
        FirstName = null;
        Changed?.Invoke();
    }

    public ClaimsPrincipal ToPrincipal()
    {
        if (!IsLoggedIn) return new ClaimsPrincipal(new ClaimsIdentity());

        var identity = new ClaimsIdentity([
            new Claim(ClaimTypes.NameIdentifier, Id.ToString()),
            new Claim(ClaimTypes.Name, Username!),
            new Claim(ClaimTypes.Role, Role!),
            new Claim(ClaimTypes.GivenName, FirstName!),
            ], authenticationType: "ApiCookie");
        
        return new ClaimsPrincipal(identity);
    }

    public bool IsLoggedIn => !string.IsNullOrEmpty(Username);
}