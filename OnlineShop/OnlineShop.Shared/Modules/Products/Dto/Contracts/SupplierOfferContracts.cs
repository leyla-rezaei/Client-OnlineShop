namespace OnlineShop.Shared.Modules.Products.Dto.Contracts
{
    public sealed record SupplierOfferDto(
    Guid Id,
    Guid VariantId,
    Guid SupplierPartyId,
    string? VendorSku,
    decimal UnitCost,
    string Currency,
    int? MinOrderQty,
    int? LeadTimeDays,
    bool IsPreferred,
    DateTime? LastOfferedAt);

    public sealed record UpsertSupplierOfferRequest(
        Guid SupplierPartyId,
        string? VendorSku,
        decimal UnitCost,
        string Currency,
        int? MinOrderQty,
        int? LeadTimeDays,
        bool IsPreferred,
        DateTime? LastOfferedAt);
}
