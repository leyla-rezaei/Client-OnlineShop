namespace OnlineShop.Shared.Modules.Products.Dto.Contracts
{
    public sealed class VariantMediaListItemDto
    {
        public Guid Id { get; init; }

        public Guid VariantId { get; init; }

        public string Url { get; init; } = default!;

        public string MediaType { get; init; } = default!;

        public bool IsPrimary { get; init; }

        public int SortOrder { get; init; }

        public string? Alt { get; init; }

        public string? Caption { get; init; }
    }
}
