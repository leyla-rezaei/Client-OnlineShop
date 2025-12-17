namespace OnlineShop.Shared.Modules.Products.Dto.Contracts
{
    public sealed class StockItemDto
    {
        public Guid Id { get; init; }

        public Guid VariantId { get; init; }

        public Guid WarehouseId { get; init; }

        public string WarehouseName { get; init; } = default!;

        public int OnHand { get; init; }

        public int Reserved { get; init; }

        public int Available { get; init; }
    }

    public class UpsertStockItemRequest
    {
        public UpsertStockItemRequest(Guid warehouseId, int onHand, int? reserved)
        {
            WarehouseId = warehouseId;
            OnHand = onHand;
            Reserved = reserved;
        }

        public Guid WarehouseId { get; set; }
        public int OnHand { get; set; }
        public int? Reserved { get; set; }
    }
}
