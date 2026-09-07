using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace TourAgency.Client.Services
{
    public class CookieAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly AuthApiClient _api;
        private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());
        public CookieAuthenticationStateProvider(AuthApiClient api, AuthState authState)
        {
            _api = api;
            authState.Changed += () => NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var user = await _api.GetCurrentUserAsync();
            if (user == null)
            {
                return new AuthenticationState(Anonymous);
            }

            var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(ClaimTypes.GivenName, user.FirstName),
            ], authenticationType: "ApiCookie");

            return new AuthenticationState(new ClaimsPrincipal(identity));
        }
    }
}
