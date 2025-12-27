using Microsoft.AspNetCore.Components.Authorization;
using OnlineShop.Shared.Services.Auth;

namespace OnlineShop.Web.Services
{
    public class WebAuthStateProvider : AuthenticationStateProvider
    {
        private readonly BaseAuthStateProvider _baseAuth;

        public WebAuthStateProvider(BaseAuthStateProvider baseAuth)
        {
            _baseAuth = baseAuth;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var user = await _baseAuth.GetUserAsync(allowJsInterop: false);
            return new AuthenticationState(user);
        }
        public void Notify()
        {
            NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
        }
    }

}
