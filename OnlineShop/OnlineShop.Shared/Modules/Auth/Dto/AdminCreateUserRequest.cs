using OnlineShop.Shared.Modules.Auth.Enums;

namespace OnlineShop.Shared.Modules.Auth.Dto
{
    public sealed class AdminCreateUserRequest
    {
        public Guid PartyId { get; init; }
        public string Email { get; init; } = default!;
        public string Password { get; init; } = default!;
        public Roles Roles { get; init; } = Roles.Customer;
    }
}
