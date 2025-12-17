using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop.Shared.Components.Products.Forms.Parts
{
    public partial class VariantOptionField
    {
        [Parameter] public Guid ProductId { get; set; }
        [Parameter] public VariantDetailDto? Variant { get; set; }
        [Parameter] public EventCallback OnChanged { get; set; }

        [Inject] private ProductVariantsService VariantService { get; set; } = default!;

        private Guid _selectedOptionId;
        private Guid _valueId;

        private async Task SaveByPost()
        {
            if (Variant == null)
                return;

            if (_selectedOptionId == Guid.Empty)
                return;

            if (_valueId == Guid.Empty)
                return;

            var req = new VariantOptionUpsertItem(_selectedOptionId, _valueId);
            await VariantService.UpsertVariantOptionAsync(ProductId, Variant.Id, req);

            if (OnChanged.HasDelegate)
                await OnChanged.InvokeAsync();
        }

        private async Task SaveByPut()
        {
            if (Variant == null)
                return;

            if (_selectedOptionId == Guid.Empty)
                return;

            if (_valueId == Guid.Empty)
                return;

            await VariantService.UpsertVariantOptionByOptionAsync(ProductId, Variant.Id, _selectedOptionId, _valueId);

            if (OnChanged.HasDelegate)
                await OnChanged.InvokeAsync();
        }
    }
}
