using System.Security.Claims;
using OnlineShop.Shared.Modules.Auth;
namespace OnlineShop.Shared.Pages.Auth
{
    public partial class SupplierDashboard
    {
        protected override string? Policy => AuthPolicies.SupplierOnly;

        private string _email = "";
        private Guid _partyId;

        private int _productsCount;
        private int _ordersCount;
        private decimal _revenue;

        protected override async Task OnAuthorizedAsync(ClaimsPrincipal user)
        {
            _email = user.FindFirst(ClaimTypes.Email)?.Value ?? "";

            var partyClaim = user.FindFirst("party_id");
            if (partyClaim is not null)
                _partyId = Guid.Parse(partyClaim.Value);

            // MVP dummy data (later from API)
            _productsCount = 12;
            _ordersCount = 4;
            _revenue = 2450;
        }
    }
}


