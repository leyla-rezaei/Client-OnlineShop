using Microsoft.JSInterop;
using OnlineShop.Shared.Services.Auth;

namespace OnlineShop.Web.Services
{
    public class WebTokenStorage : ITokenStorage
    {
        private readonly IJSRuntime _js;

        public WebTokenStorage(IJSRuntime js)
        {
            _js = js;
        }

        public Task SetTokenAsync(string token) =>
            _js.InvokeVoidAsync("localStorage.setItem", "access_token", token).AsTask();

        public async Task<string?> GetTokenAsync()
        {
            var token = await _js.InvokeAsync<string?>("localStorage.getItem", "access_token");
            return string.IsNullOrEmpty(token) ? null : token;
        }

        public Task RemoveTokenAsync() =>
            _js.InvokeVoidAsync("localStorage.removeItem", "access_token").AsTask();
    }

}
