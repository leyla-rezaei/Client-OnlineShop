using System.Security.Claims;

namespace OnlineShop.Shared.Modules.Auth
{
    public static class JwtClaimMapper
    {
        public static IEnumerable<Claim> Map(Dictionary<string, object> claims)
        {
            foreach (var kvp in claims)
            {
                if (kvp.Key == "role" || kvp.Key == "roles")
                {
                    yield return new Claim(ClaimTypes.Role, kvp.Value.ToString()!);
                }
                else if (kvp.Key == "email")
                {
                    yield return new Claim(ClaimTypes.Email, kvp.Value.ToString()!);
                }
                else
                {
                    yield return new Claim(kvp.Key, kvp.Value.ToString()!);
                }
            }
        }
    }

}
