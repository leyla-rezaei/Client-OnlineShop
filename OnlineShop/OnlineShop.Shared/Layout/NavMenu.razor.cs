using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Services.Auth;

namespace OnlineShop.Shared.Layout
{
    public partial class NavMenu : IDisposable
    {
        [Inject] private BaseAuthStateProvider BaseAuth { get; set; } = default!;
        [Inject] private AuthStateNotifier AuthNotifier { get; set; } = default!;

        private bool _isAdmin;
        private bool _isSupplier;
        private bool _isAuthenticated;
        private bool _initialized;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender || _initialized) return;
            _initialized = true;

            await LoadUser();
            AuthNotifier.OnChange += OnAuthStateChanged;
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
            {
                _isAdmin = false;
                _isSupplier = false;
                return;
            }

            _isAdmin = user.IsInRole("Admin");
            _isSupplier = user.IsInRole("Supplier");
        }

        public void Dispose()
        {
            AuthNotifier.OnChange -= OnAuthStateChanged;
        }
    }
}
