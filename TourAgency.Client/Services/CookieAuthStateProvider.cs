using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace TourAgency.Client.Services
{
    public class CookieAuthStateProvider : AuthenticationStateProvider
    {
        private readonly AuthState _authState;
        public CookieAuthStateProvider(AuthState authState)
        {
            _authState = authState;
            authState.Changed += () => NotifyAuthenticationStateChanged(
                Task.FromResult(new AuthenticationState(_authState.ToPrincipal())));
        }
        public override Task<AuthenticationState> GetAuthenticationStateAsync() =>
            Task.FromResult(new AuthenticationState(_authState.ToPrincipal()));
    }
}
