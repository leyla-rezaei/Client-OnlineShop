using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Modules.Auth;
using OnlineShop.Shared.Services.Auth;
using System.Security.Claims;

namespace OnlineShop.Shared.Pages.Auth
{
    public abstract class BaseProtectedPage : ComponentBase
    {
        [Inject] protected BaseAuthStateProvider BaseAuth { get; set; } = default!;
        [Inject] protected NavigationManager Navigation { get; set; } = default!;

        protected virtual string? Policy => null;
        protected ClaimsPrincipal? User;

        private bool _checked;
        protected override async Task OnInitializedAsync()
        {
            User = await BaseAuth.GetUserAsync(allowJsInterop: true);

            if (!User.Identity?.IsAuthenticated ?? true)
            {
                Navigation.NavigateTo("/login", true);
                return;
            }

            if (Policy != null && !AuthPolicies.CheckPolicy(User, Policy))
            {
                Navigation.NavigateTo("/forbidden", true);
                return;
            }

            await OnAuthorizedAsync(User);
        }

        protected virtual Task OnAuthorizedAsync(ClaimsPrincipal user)
            => Task.CompletedTask;
    }
}

