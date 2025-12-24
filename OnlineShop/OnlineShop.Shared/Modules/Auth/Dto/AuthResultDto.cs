using OnlineShop.Shared.Modules.Auth.Enums;

namespace OnlineShop.Shared.Modules.Auth.Dto
{
    public sealed record AuthResultDto(
    string AccessToken,
    Guid UserId,
    Guid PartyId,
    string Email,
    Roles Roles);
}
