using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Services.Auth;

namespace OnlineShop.Shared.Pages
{
    public partial class Home
    {
        private string factor => FormFactor.GetFormFactor();
        private string platform => FormFactor.GetPlatform();
        [Inject] IFormFactor FormFactor { get; set; } = default!;
        [Inject] BaseAuthStateProvider BaseAuth { get; set; } = default!;
        [Inject] NavigationManager Navigation { get; set; } = default!;

        //protected override async Task OnInitializedAsync()
        //{
        //    var user = await BaseAuth.GetUserAsync(allowJsInterop: true);

        //    // Only Admin should not see Home
        //    if (user.Identity?.IsAuthenticated == true &&
        //        user.IsInRole("Admin"))
        //    {
        //        Navigation.NavigateTo("/login", replace: true);
        //    }
        //}
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;

            var user = await BaseAuth.GetUserAsync(allowJsInterop: true);
            if (user.IsInRole("Admin"))
            {
                // redirect to login for admin
                Navigation.NavigateTo("/login", true);
            }
        }

    }
}
