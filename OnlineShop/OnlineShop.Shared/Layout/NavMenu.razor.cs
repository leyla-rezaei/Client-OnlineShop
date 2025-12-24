using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Services.Auth;

namespace OnlineShop.Shared.Layout
{
    public partial class NavMenu
    {
        [Inject] private BaseAuthStateProvider BaseAuth { get; set; } = default!;
        [Inject] private AuthStateNotifier AuthNotifier { get; set; } = default!;

        private bool _isAdmin;
        private bool _isAuthenticated;
        protected override async Task OnInitializedAsync()
        {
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
            var user = await BaseAuth.GetUserAsync();
            _isAuthenticated = user.Identity?.IsAuthenticated == true;
            _isAdmin = user.IsInRole("Admin");
        }
      
        public void Dispose()
        {
            AuthNotifier.OnChange -= OnAuthStateChanged;
        }
    }
}