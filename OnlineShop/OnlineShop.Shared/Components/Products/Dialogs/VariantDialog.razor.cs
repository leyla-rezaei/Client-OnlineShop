using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;

namespace OnlineShop.Shared.Components.Products.Dialogs
{
    public partial class VariantDialog
    {
        [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

        [Parameter] public Guid ProductId { get; set; }
        [Parameter] public VariantDetailDto? Variant { get; set; }

        private void CloseOk()
        {
            MudDialog.Close(DialogResult.Ok(true));
        }

        private void Cancel()
        {
            MudDialog.Cancel();
        }
    }
}
