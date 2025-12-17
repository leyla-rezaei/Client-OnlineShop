using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Modules.Products.Dto;

namespace OnlineShop.Shared.Components.Products.Forms.Parts
{
    public partial class ProductCategoriesField
    {
        [Parameter] public List<CategoryBrifResponseDto> Categories { get; set; } = new();
        [Parameter] public List<Guid> SelectedCategories { get; set; } = new();
        [Parameter] public EventCallback<List<Guid>> SelectedCategoriesChanged { get; set; }

        private HashSet<Guid> SelectedCategoriesHashSet { get; set; } = new();

        protected override void OnInitialized()
        {
            //initialize only once
            SelectedCategoriesHashSet = SelectedCategories != null
                ? new HashSet<Guid>(SelectedCategories)
                : new HashSet<Guid>();
        }

        private async Task OnSelectionChanged(HashSet<Guid> newSelection)
        {
            //new reference given by MudSelect
            SelectedCategoriesHashSet = newSelection;

            //pdate the main list
            SelectedCategories = newSelection.ToList();
            if (SelectedCategoriesChanged.HasDelegate)
                await SelectedCategoriesChanged.InvokeAsync(SelectedCategories);
        }
      
        public async Task SyncSelectedCategories()
        {
            SelectedCategories = new List<Guid>(SelectedCategoriesHashSet);
            if (SelectedCategoriesChanged.HasDelegate)
                await SelectedCategoriesChanged.InvokeAsync(SelectedCategories);
        }

    }
}

