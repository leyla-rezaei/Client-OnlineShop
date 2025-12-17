using System.Text.Json;


namespace OnlineShop.Shared.Modules.Products.Dto.Contracts
{
    public sealed class ProductAttributeDto
    {
        public Guid Id { get; init; }

        public string Key { get; init; } = default!;

        public string? DataType { get; init; }

        public string? Unit { get; init; }

        public int SortOrder { get; init; }

        public JsonDocument? Value { get; init; }

        public IReadOnlyList<ProductAttributeLocalizationDto> Localizations { get; init; } =
            Array.Empty<ProductAttributeLocalizationDto>();
    }

    public sealed class ProductAttributeLocalizationDto
    {
        public string Locale { get; init; } = default!;

        public string? DisplayName { get; init; }

        public string? UnitDisplayName { get; init; }

        public string? Description { get; init; }
    }
}
