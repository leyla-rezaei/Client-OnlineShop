using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Services.Auth;
using System.Security.Claims;

namespace OnlineShop.Shared.Pages.Auth
{
    public partial class Profile
    {
        [Inject] private BaseAuthStateProvider BaseAuth { get; set; } = default!;
        [Inject] private NavigationManager Nav { get; set; } = default!;
        [Inject] private AuthStateNotifier AuthNotifier { get; set; } = default!;

        private string _email = "";
        private string _roles = "";
        private string _initials = "?";
        private bool _checked;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender || _checked)
                return;

            _checked = true;

            var user = await BaseAuth.GetUserAsync(allowJsInterop: true);

            if (!user.Identity?.IsAuthenticated ?? true)
            {
                Nav.NavigateTo("/login", true);
                return;
            }

            _email = user.FindFirst(ClaimTypes.Email)?.Value ?? "";
            _roles = string.Join(", ",
                user.Claims
                    .Where(c => c.Type == ClaimTypes.Role)
                    .Select(c => c.Value));

            _initials = _email.Length > 1
                ? _email[..2].ToUpper()
                : "?";

            StateHasChanged();
        }

        private async Task Logout()
        {
            await BaseAuth.RemoveTokenAsync();
            AuthNotifier.Notify();
            Navigation.NavigateTo("/login", replace: true);
        }
    }
}
