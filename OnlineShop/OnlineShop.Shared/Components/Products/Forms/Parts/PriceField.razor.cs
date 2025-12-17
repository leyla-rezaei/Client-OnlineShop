using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Modules.Products.Enums;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop.Shared.Components.Products.Forms.Parts
{
    public partial class PriceField
    {

        [Parameter] public Guid ProductId { get; set; }
        [Parameter] public Guid VariantId { get; set; }
        [Parameter] public EventCallback OnChanged { get; set; }

        [Inject] ProductVariantsService VariantService { get; set; } = default!;
       

        private List<PriceDto> _prices = new();
        private decimal _amount;
        private string _currency = "USD";
        private PriceType _priceType = PriceType.List;

        protected override async Task OnParametersSetAsync()
        {
            await LoadPrices();
        }

        private async Task LoadPrices()
        {
            if (VariantId == Guid.Empty) return;
            var v = await VariantService.GetVariantAsync(ProductId, VariantId);
            _prices = v?.Prices.ToList() ?? new List<PriceDto>();
        }

        private async Task AddPrice()
        {
            var req = new UpsertPriceRequest { Type = _priceType, Amount = _amount, Currency = _currency };
            var id = await VariantService.UpsertPriceAsync(ProductId, VariantId, req);
            if (id.HasValue) await LoadPrices();
            if (OnChanged.HasDelegate) await OnChanged.InvokeAsync();
        }

        private async Task DeletePrice(Guid priceId)
        {
            var ok = await VariantService.RemovePriceAsync(ProductId, VariantId, priceId);
            if (ok) await LoadPrices();
            if (OnChanged.HasDelegate) await OnChanged.InvokeAsync();
        }
    }
}

