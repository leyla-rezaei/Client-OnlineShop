using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Products.Dto;


namespace OnlineShop.Shared.Components.Products.Dialogs
{
    public partial class CategoriesDialog
    {
        [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;
        [Parameter] public List<CategoryBrifResponseDto>? Categories { get; set; }
        [Parameter] public string? Title { get; set; }

        private void Close() => MudDialog.Cancel();
    }
}

