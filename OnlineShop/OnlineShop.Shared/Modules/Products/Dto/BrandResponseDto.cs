using OnlineShop.Shared.Modules.Products.Dto.ValueObjects;

namespace OnlineShop.Shared.Modules.Products.Dto
{
    public sealed class BrandResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Website { get; set; }

        public IReadOnlyList<BrandLocalizationResponseDto> Localization { get; set; } =
            Array.Empty<BrandLocalizationResponseDto>();
    };

    public sealed record BrandBrifResponseDto(Guid Id, string Name, string DisplayName, string? Website);

    public sealed class BrandLocalizationResponseDto
    {
        public string Culture { get; set; }

        public string? DisplayName { get; set; }
        public string? Description { get; set; }
        public SeoData? Seo { get; set; }
    }
}
