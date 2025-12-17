using OnlineShop.Shared.Modules.Products.Dto.ValueObjects;

namespace OnlineShop.Shared.Modules.Products.Dto
{
    public sealed record UpsertProductLocalizationRequestItem(
     string Culture,
     string Title,
     string Slug,
     string? Subtitle,
     string? Description,
     SeoData? Seo
 );
}
