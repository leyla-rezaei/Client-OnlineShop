using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Services.Auth;
using System.Security.Claims;

namespace OnlineShop.Shared.Layout
{
    public partial class UserMenu : IDisposable
    {
        [Inject] private BaseAuthStateProvider BaseAuth { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] private AuthStateNotifier AuthNotifier { get; set; } = default!;

        private bool _initialized;
        private bool _isAuthenticated;
        private string _email = "User";
        private List<string> _roles = new();
        protected override async Task OnInitializedAsync()
        {
            AuthNotifier.OnChange += OnAuthStateChanged;
            await LoadUser();
        }

        private async void OnAuthStateChanged()
        {
            await LoadUser();
            await InvokeAsync(StateHasChanged);
        }

        private async Task LoadUser()
        {
            var user = await BaseAuth.GetUserAsync(allowJsInterop: true);
            _isAuthenticated = user.Identity?.IsAuthenticated == true;

            if (!_isAuthenticated)
                return;

            if (_isAuthenticated)
            {
                _email = user.FindFirst(ClaimTypes.Email)?.Value ?? "User";
                _roles = user.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
            }
        }

        public void Dispose()
        {
            AuthNotifier.OnChange -= OnAuthStateChanged;
        }

        private async Task LogoutAsync()
        {
            await BaseAuth.RemoveTokenAsync();
            AuthNotifier.Notify();
            //sync the entire ui
            Navigation.NavigateTo("/login", replace: true);
        }
    }
}
