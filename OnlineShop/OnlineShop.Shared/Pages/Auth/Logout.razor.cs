using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Services.Auth;

namespace OnlineShop.Shared.Pages.Auth
{
    public partial class Logout
    {
        [Inject] private BaseAuthStateProvider BaseAuth { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] private AuthStateNotifier AuthNotifier { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            await BaseAuth.RemoveTokenAsync();
            AuthNotifier.Notify();
            Navigation.NavigateTo("/login", replace: true);
        }
    }
}
