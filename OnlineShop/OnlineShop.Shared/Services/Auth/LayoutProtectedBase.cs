using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Modules.Auth;

namespace OnlineShop.Shared.Services.Auth
{
    public abstract class ProtectedLayoutBase : LayoutComponentBase
    {
        [Inject] protected BaseAuthStateProvider BaseAuth { get; set; } = default!;
        [Inject] protected NavigationManager Nav { get; set; } = default!;

        protected virtual string? Policy => null;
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

            if (Policy != null && !AuthPolicies.CheckPolicy(user, Policy))
            {
                Nav.NavigateTo("/forbidden", true);
            }
        }
    }

}
