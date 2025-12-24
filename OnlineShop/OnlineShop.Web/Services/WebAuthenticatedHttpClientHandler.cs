using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Services.Auth;
using System.Net;
using System.Net.Http.Headers;

namespace OnlineShop.Web.Services
{
    public class WebAuthenticatedHttpClientHandler : DelegatingHandler
    {
        private readonly ITokenStorage _tokenStorage;
        private readonly NavigationManager _navigation;
        private readonly ISnackbar _snackbar;

        public WebAuthenticatedHttpClientHandler(
            ITokenStorage tokenStorage,
            NavigationManager navigation,
             ISnackbar snackbar)
        {
            _tokenStorage = tokenStorage;
            _navigation = navigation;
            _snackbar = snackbar;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var token = await _tokenStorage.GetTokenAsync();
            if (!string.IsNullOrWhiteSpace(token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await _tokenStorage.RemoveTokenAsync();

                _snackbar.Add("your timeout has expired. please log in again.",
                   Severity.Warning,
                  config =>
                {
                    config.VisibleStateDuration = 4000;
                    config.ShowCloseIcon = true;
                });

                _navigation.NavigateTo("/login", replace: true);
            }
            return response;
        }
    }
}
