using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Modules.Products.Dto.ValueObjects;
using OnlineShop.Shared.Modules.Products.Enums;

namespace OnlineShop.Shared.Modules.Products.Dto
{
    public sealed record ProductListItemDto(
     Guid Id,
     string? Code,
     ProductStatus Status,
     bool IsVisible,
     string? DefaultTitle,
     IEnumerable<CategoryBrifResponseDto> Categories,
     Guid? BrandId,
     string? BrandTitle,
     DateTime? CreatedAt,
     string? CreatedBy,
     DateTime? PublishedAt
 );

    public sealed record ProductDetailDto
    {
        public Guid Id { get; init; }
        public string? Code { get; init; }
        public ProductStatus Status { get; init; }
        public bool IsVisible { get; init; }
        public Guid? BrandId { get; init; }
        public DateTime? PublishedAt { get; init; }


        public BrandBrifResponseDto? Brand { get; set; }
        public IReadOnlyList<ProductLocalizationDto> Localizations { get; init; } = Array.Empty<ProductLocalizationDto>();

        public IReadOnlyList<CategoryBrifResponseDto> Categories { get; init; } = Array.Empty<CategoryBrifResponseDto>();

        public IReadOnlyList<MediaListItemDto> Media { get; init; } = Array.Empty<MediaListItemDto>();

        public IReadOnlyList<ProductAttributeDto> Attributes { get; init; } = Array.Empty<ProductAttributeDto>();

        public IReadOnlyList<VariantDetailDto> Variants { get; init; } = Array.Empty<VariantDetailDto>();
    }

    public sealed record ProductLocalizationDto(
        string Locale,
        string Title,
        string? Subtitle,
        string Slug,
        string? Description,
        SeoData Seo
    );


    public sealed record UpsertProductLocalizationItem(
        string Locale,
        string Title,
        string Slug,
        string? Subtitle,
        string? Description,
        SeoData? Seo
    );
}