namespace OnlineShop.Shared.Modules.Auth.Dto
{
    public sealed class LoginRequest
    {
        public string Email { get; init; } = default!;
        public string Password { get; init; } = default!;
    }
}
