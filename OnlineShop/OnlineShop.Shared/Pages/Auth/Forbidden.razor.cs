using Microsoft.AspNetCore.Components;

namespace OnlineShop.Shared.Pages.Auth
{
    public partial class Forbidden
    {
        [Inject] private NavigationManager Nav { get; set; } = default!;
        void GoHome() => Nav.NavigateTo("/");
    }
}
