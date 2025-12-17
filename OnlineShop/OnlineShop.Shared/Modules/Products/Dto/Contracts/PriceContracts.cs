using OnlineShop.Shared.Modules.Products.Enums;

namespace OnlineShop.Shared.Modules.Products.Dto.Contracts
{
    public sealed class PriceDto
    {
        public PriceDto(Guid id, Guid variantId, decimal amount, string currency, PriceType type, DateTime? validFrom,
            DateTime? validTo)
        {
            Id = id;
            VariantId = variantId;
            Amount = amount;
            Currency = currency;
            Type = type;
            ValidFrom = validFrom;
            ValidTo = validTo;
        }

        public Guid Id { get; init; }

        public Guid VariantId { get; init; }

        public decimal Amount { get; init; }

        public string Currency { get; init; }

        public PriceType Type { get; init; }

        public DateTime? ValidFrom { get; init; }

        public DateTime? ValidTo { get; init; }
    }

    public class UpsertPriceRequest
    {
        public PriceType Type { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public DateTime? ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
}
