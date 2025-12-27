using System.Security.Claims;

namespace OnlineShop.Shared.Modules.Auth
{
    public static class AuthPolicies
    {
        public const string AdminOnly = "AdminOnly";
        public const string SupplierOnly = "SupplierOnly";
        public static bool CheckPolicy(ClaimsPrincipal user, string policy)
        {
            return policy switch
            {
                AdminOnly => user.IsInRole("Admin"),
                SupplierOnly => user.IsInRole("Supplier"),
                _ => true //default policy everyone is allowed
            };
        }
    }
}