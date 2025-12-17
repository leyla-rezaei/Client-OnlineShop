using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace OnlineShop.Shared.Components.Products.Dialogs
{
        public partial class ProductManageDialog
        {
            [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;
            [Parameter] public Guid? ProductId { get; set; }

            private void Close() => MudDialog.Close();

            private void HandleSaved() => MudDialog.Close();
        }
    }

