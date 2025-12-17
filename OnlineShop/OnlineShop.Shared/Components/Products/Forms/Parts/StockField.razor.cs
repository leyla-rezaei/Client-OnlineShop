using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop.Shared.Components.Products.Forms.Parts
{
    public partial class StockField
    {
            [Parameter] public Guid ProductId { get; set; }
            [Parameter] public Guid VariantId { get; set; }
            [Parameter] public EventCallback OnChanged { get; set; }

            [Inject] ProductVariantsService VariantService { get; set; } = default!;

            private string _warehouseId = "";
            private int _onHand = 0;
            private List<StockItemDto> _stock = new();

            protected override async Task OnParametersSetAsync()
            {
                await Load();
            }

            private async Task Load()
            {
                if (VariantId == Guid.Empty) return;
                var v = await VariantService.GetVariantAsync(ProductId, VariantId);
                _stock = v?.Stock.ToList() ?? new();
            }

            private async Task AddStock()
            {
                if (!Guid.TryParse(_warehouseId, out var wid))
                    return;
               
                var req = new UpsertStockItemRequest(wid, _onHand, null);
                var id = await VariantService.UpsertStockAsync(ProductId, VariantId, req);
                if (id.HasValue) await Load();
                if (OnChanged.HasDelegate) await OnChanged.InvokeAsync();
            }
        }
    }

