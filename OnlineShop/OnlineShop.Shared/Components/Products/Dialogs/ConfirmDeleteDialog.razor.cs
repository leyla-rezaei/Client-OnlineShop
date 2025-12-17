using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace OnlineShop.Shared.Components.Products.Dialogs
{
    public partial class ConfirmDeleteDialog
    {
        [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;
        [Parameter] public string ContentText { get; set; } = "Are you sure you want to delete this item?";

        private void Confirm()
        {
            MudDialog.Close(DialogResult.Ok(true));
        }

        private void Cancel()
        {
            MudDialog.Cancel();
        }
    }
}
