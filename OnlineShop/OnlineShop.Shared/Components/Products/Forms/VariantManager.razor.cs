using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Components.Products.Dialogs;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop.Shared.Components.Products.Forms
{
    public partial class VariantManager
    {
        [Parameter] public Guid ProductId { get; set; }

        [Inject] ProductVariantsService VariantService { get; set; } = default!;
        [Inject] IDialogService DialogService { get; set; } = default!;

        private List<VariantListItemDto> _variants = new();
        private VariantDetailDto? _editingVariant;
        private bool _editing = false;

        protected override async Task OnInitializedAsync()
        {
            await ReloadAsync();
        }

        public async Task ReloadAsync()
        {
            try
            {
                _variants = await VariantService.ListVariantsAsync(ProductId);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Failed to load variants: {ex.Message}");
            }
            _editing = false;
            StateHasChanged();
        }

        private void OpenCreateDialog()
        {
            _editingVariant = new VariantDetailDto { ProductId = ProductId, Sku = "", IsActive = true };
            _editing = true;
        }

        private async Task EditVariantAsync(Guid variantId)
        {
            try
            {
                _editingVariant = await VariantService.GetVariantAsync(ProductId, variantId);
                if (_editingVariant != null)
                    _editing = true;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error fetching variant: {ex.Message}");
            }
        }

        private async Task ToggleActivationAsync(VariantListItemDto item, bool isActive)
        {
            var previousIndex = _variants.IndexOf(item);
            if (previousIndex == -1) return;

            var previousItem = item;
            var updatedItem = item with { IsActive = isActive }; // نسخه جدید با مقدار جدید

            _variants[previousIndex] = updatedItem; // Optimistic UI
            StateHasChanged();

            try
            {
                var ok = await VariantService.SetVariantActivationAsync(ProductId, item.Id, isActive);
                if (!ok)
                {
                    // rollback
                    _variants[previousIndex] = previousItem;
                    StateHasChanged();
                }
            }
            catch (Exception ex)
            {
                // rollback
                _variants[previousIndex] = previousItem;
                Console.Error.WriteLine($"Activation failed: {ex.Message}");
                StateHasChanged();
            }
        }

        private async Task ConfirmRemoveAsync(Guid variantId)
        {
            var parameters = new DialogParameters { ["ContentText"] = "Are you sure you want to delete this variant?" };
            var options = new DialogOptions { CloseOnEscapeKey = true };
            var dialog = await DialogService.ShowAsync<ConfirmDeleteDialog>("Confirm", parameters, options);
            var result = await dialog.Result;
            if (!result.Canceled)
                await RemoveVariantAsync(variantId);
        }

        private async Task RemoveVariantAsync(Guid variantId)
        {
            // Optimistic UI: حذف از لیست قبل از درخواست
            var index = _variants.FindIndex(v => v.Id == variantId);
            if (index == -1) return;

            var removed = _variants[index];
            _variants.RemoveAt(index);
            StateHasChanged();
            try
            {
                var ok = await VariantService.RemoveVariantAsync(ProductId, variantId);
                if (!ok)
                {
                    // rollback
                    _variants.Insert(index, removed);
                    StateHasChanged();
                }
            }
            catch (Exception ex)
            {
                _variants.Insert(index, removed); // rollback
                Console.Error.WriteLine($"Remove error: {ex.Message}");
                StateHasChanged();
            }
           
        }

        private void CancelEdit()
        {
            _editing = false;
            _editingVariant = null;
        }
    }
}
