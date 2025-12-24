using OnlineShop.Shared.Modules.Auth.Dto;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Services.Auth
{
    public sealed class AuthService : IAuthService
    {
        private readonly HttpClientHelper _helper;
        public AuthService(HttpClientHelper helper)
        {
            _helper = helper;
        }

        public async Task<AuthResultDto?> LoginAsync(string email, string password, CancellationToken ct = default)
        {
            var body = new LoginRequest
            {
                Email = email,
                Password = password
            };

            return await _helper.Post<AuthResultDto>(
                $"login",
                body,
                ct
            );
        }

        public async Task<AuthResultDto?> RegisterAsync(AdminCreateUserRequest request, CancellationToken ct = default)
        {
            return await _helper.Post<AuthResultDto>(
                $"register",
                request,
                ct
            );
        }
    }
}
