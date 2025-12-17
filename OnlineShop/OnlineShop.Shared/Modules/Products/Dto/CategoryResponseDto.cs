using OnlineShop.Shared.Modules.Products.Dto.ValueObjects;

namespace OnlineShop.Shared.Modules.Products.Dto
{
    public sealed record CategoryResponseDto(
    Guid CategoryId,
    string Name,
    string Slug,
    string? Description,
    SeoData Seo);

    public sealed record CategoryBrifResponseDto(Guid Id, string Name);
}
