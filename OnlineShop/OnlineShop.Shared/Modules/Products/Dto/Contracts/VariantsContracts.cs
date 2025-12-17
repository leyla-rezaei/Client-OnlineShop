using OnlineShop.Shared.Modules.Products.Dto.ValueObjects;

namespace OnlineShop.Shared.Modules.Products.Dto.Contracts
{
    public sealed record VariantListItemDto(
        Guid Id,
        Guid ProductId,
        string Sku,
        string? Barcode,
        bool IsActive,
        string OptionSignature
    );

    public sealed record VariantDetailDto
    {
        public Guid Id { get; init; }
        public Guid ProductId { get; init; }
        public string Sku { get; init; } = default!;
        public string? Barcode { get; init; }
        public bool IsActive { get; init; }
        public Dimensions? Dimensions { get; init; }
        public string OptionSignature { get; init; } = string.Empty;

        public IReadOnlyList<PriceDto> Prices { get; init; } = Array.Empty<PriceDto>();
        public IReadOnlyList<VariantOptionPairDto> Options { get; init; } = Array.Empty<VariantOptionPairDto>();
        public IReadOnlyList<SupplierOfferDto> SupplierOffers { get; init; } = Array.Empty<SupplierOfferDto>();
        public IReadOnlyList<VariantMediaListItemDto> Media { get; init; } = Array.Empty<VariantMediaListItemDto>();
        public IReadOnlyList<StockItemDto> Stock { get; init; } = Array.Empty<StockItemDto>();
    }

    public sealed record VariantOptionPairDto(Guid OptionId, string OptionName, Guid ValueId, string Value);

    public sealed record CreateVariantRequest(
        Guid ProductId,
        string Sku,
        string? Barcode,
        bool IsActive,
        Dimensions? Dimensions,
        List<VariantOptionUpsertItem> OptionValues,
        List<VariantLocalizationUpsertItem>? Localizations
    );

    public class UpdateVariantRequest
    {
        public Dimensions? Dimensions { get; set; }

        public bool? IsActive { get; set; }

        public string? Barcode { get; set; }

        public string? Sku { get; set; }
    }

    public sealed record VariantOptionUpsertItem(Guid OptionId, Guid ValueId);

    public record VariantLocalizationUpsertItem
    {
        public string Culture { get; init; } = "";
        public string? DisplayName { get; init; } = "";
    }


}