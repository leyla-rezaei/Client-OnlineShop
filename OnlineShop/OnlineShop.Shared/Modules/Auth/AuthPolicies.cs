using System.Security.Claims;

namespace OnlineShop.Shared.Modules.Auth
{
    public static class AuthPolicies
    {
        public const string AdminOnly = "AdminOnly";

        public static bool CheckPolicy(ClaimsPrincipal user, string policy)
        {
            return policy switch
            {
                AdminOnly => user.IsInRole("Admin"),
                _ => true //default policy everyone is allowed
            };
        }
    }

}
