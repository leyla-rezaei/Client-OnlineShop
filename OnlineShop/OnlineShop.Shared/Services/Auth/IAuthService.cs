using OnlineShop.Shared.Modules.Auth.Dto;

namespace OnlineShop.Shared.Services.Auth
{
    public interface IAuthService
    {
        Task<AuthResultDto?> LoginAsync(string email, string password, CancellationToken ct = default);
        Task<AuthResultDto?> RegisterAsync(AdminCreateUserRequest request, CancellationToken ct = default);
    }
}
