using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop.Shared.Components.Products.Forms.Parts
{
    public partial class OptionField
    {
        [Parameter] public Guid ProductId { get; set; }
        [Parameter] public VariantDetailDto? Variant { get; set; }
        [Parameter] public EventCallback OnChanged { get; set; }

        [Inject] ProductVariantsService VariantService { get; set; } = default!;

        private string _optIdText = string.Empty;
        private string _valIdText = string.Empty;

        private string _putOptIdText = string.Empty;
        private string _putValIdText = string.Empty;

        private string _removeOptIdText = string.Empty;

        private async Task AddOptionPost()
        {
            Guid optId = Guid.Empty;
            Guid valId = Guid.Empty;

            //check OptionId
            if (!string.IsNullOrWhiteSpace(_optIdText) && !Guid.TryParse(_optIdText, out optId))
                return;
            //check ValueId 
            if (!string.IsNullOrWhiteSpace(_valIdText) && !Guid.TryParse(_valIdText, out valId))
                return;

            var req = new VariantOptionUpsertItem(optId, valId);
            await VariantService.UpsertVariantOptionAsync(ProductId, Variant!.Id, req);
            if (OnChanged.HasDelegate)
                await OnChanged.InvokeAsync();
        }

        private async Task SetOptionPut()
        {
            if (!Guid.TryParse(_putOptIdText, out var optId) || !Guid.TryParse(_putValIdText, out var valId))
                return;

            await VariantService.UpsertVariantOptionByOptionAsync(ProductId, Variant!.Id, optId, valId);

            if (OnChanged.HasDelegate)
                await OnChanged.InvokeAsync();
        }

        private async Task RemoveOption()
        {
            if (!Guid.TryParse(_removeOptIdText, out var optId))
                return;

            await VariantService.RemoveVariantOptionAsync(ProductId, Variant!.Id, optId);

            if (OnChanged.HasDelegate)
                await OnChanged.InvokeAsync();
        }
    }
}
