using OnlineShop.Shared.Modules.Auth;
using System.Security.Claims;
using System.Text.Json;

namespace OnlineShop.Shared.Services.Auth
{
    public class BaseAuthStateProvider
    {
        private readonly ITokenStorage _tokenStorage;
        private readonly ClaimsPrincipal _anonymous = new ClaimsPrincipal(new ClaimsIdentity());

        public BaseAuthStateProvider(ITokenStorage tokenStorage)
        {
            _tokenStorage = tokenStorage;
        }
        /// <summary>
        /// allowJsInterop: set to false when prerendering
        /// </summary>
        public async Task<ClaimsPrincipal> GetUserAsync(bool allowJsInterop = true)
        {
            if (!allowJsInterop)
                return _anonymous;

            var token = await _tokenStorage.GetTokenAsync();
            if (string.IsNullOrWhiteSpace(token))
                return _anonymous;

            var claims = ParseClaimsFromJwt(token);

            if (IsTokenExpired(claims))
            {
                await RemoveTokenAsync();
                return _anonymous;
            }

            return new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"));
        }

        public Task SetTokenAsync(string token) => _tokenStorage.SetTokenAsync(token);
        public Task RemoveTokenAsync() => _tokenStorage.RemoveTokenAsync();

        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var payload = jwt.Split('.')[1];
            var jsonBytes = ParseBase64WithoutPadding(payload);
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes)!;
            return JwtClaimMapper.Map(keyValuePairs);
        }

        private byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }

        private bool IsTokenExpired(IEnumerable<Claim> claims)
        {
            var expClaim = claims.FirstOrDefault(c => c.Type == "exp");
            if (expClaim == null) return true;

            var exp = DateTimeOffset.FromUnixTimeSeconds(long.Parse(expClaim.Value));
            return exp < DateTimeOffset.UtcNow;
        }
    }
}
