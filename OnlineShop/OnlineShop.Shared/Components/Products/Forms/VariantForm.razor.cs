using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Components.Products.Forms.Parts;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Modules.Products.ViewModels;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Services.Common;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop.Shared.Components.Products.Forms
{
    public partial class VariantForm
    {
        [Parameter] public Guid ProductId { get; set; }
        [Parameter] public VariantDetailDto? Variant { get; set; }
        [Parameter] public EventCallback OnSaved { get; set; }
        [Parameter] public EventCallback OnCanceled { get; set; }

        [Inject] private ProductVariantsService VariantService { get; set; } = default!;
        [Inject] private SettingsService SettingsService { get; set; } = default!;
        [Inject] private LanguageSelectionCoordinator LanguageCoordinator { get; set; } = default!;

        private MudForm? _form;
        private UpdateVariantRequest Model { get; set; } = new();
        private VariantDetailDto _currentVariant = default!;

        // ViewModel برای لوکالیزیشن
        private VariantLocalizationViewModel _localizationViewModel = default!;
        private VariantLocalization? _localizationRef;

        [Parameter] public List<LanguageOption> Languages { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            var langsPaged = await SettingsService.GetLanguagesAsync();
            Languages = langsPaged.Items.Select(l => new LanguageOption(l.Id, l.Name)).ToList();
            if (!Languages.Any()) Languages = new List<LanguageOption> { new("en-US", "English") };

            _localizationViewModel = new VariantLocalizationViewModel(LanguageCoordinator);
        }

        protected override async Task OnParametersSetAsync()
        {
            await _localizationViewModel.InitializeAsync(Languages);

            if (Variant != null && Variant.Id != Guid.Empty)
            {
                _currentVariant = Variant;
                Model = new UpdateVariantRequest
                {
                    Sku = Variant.Sku,
                    Barcode = Variant.Barcode,
                    Dimensions = Variant.Dimensions,
                    IsActive = Variant.IsActive
                };

                // بارگذاری داده‌های واقعی از سرور و ست کردن ViewModel
                var variantFromServer = await VariantService.GetVariantAsync(ProductId, _currentVariant.Id);
                if (variantFromServer?.Options != null)
                {
                    foreach (var option in variantFromServer.Options)
                    {
                        _localizationViewModel.SetDisplayName(_localizationViewModel.SelectedLanguage, option.OptionName);
                    }
                }
            }
            else
            {
                _currentVariant = new VariantDetailDto
                {
                    Id = Guid.Empty,
                    ProductId = ProductId,
                    Sku = "",
                    IsActive = true
                };
                Model = new UpdateVariantRequest { IsActive = true };
            }
        }

        private async Task SaveAsync()
        {
            if (_form != null) await _form.Validate();
            if (_form != null && !_form.IsValid) return;

            var localizations = _localizationViewModel.Localizations.Values.ToList();

            if (_currentVariant.Id == Guid.Empty)
            {
                var createReq = new CreateVariantRequest(
                    ProductId,
                    Model.Sku ?? string.Empty,
                    Model.Barcode,
                    Model.IsActive ?? true,
                    Model.Dimensions,
                    new List<VariantOptionUpsertItem>(),
                    localizations
                );

                var newId = await VariantService.CreateVariantAsync(ProductId, createReq);
                if (newId.HasValue)
                {
                    _currentVariant = (await VariantService.GetVariantAsync(ProductId, newId.Value))!;
                    if (OnSaved.HasDelegate) await OnSaved.InvokeAsync();
                }
            }
            else
            {
                await VariantService.UpdateVariantAsync(ProductId, _currentVariant.Id, Model);

                if (localizations.Any())
                {
                    await VariantService.UpsertVariantLocalizationsAsync(ProductId, _currentVariant.Id, localizations);
                }

                if (OnSaved.HasDelegate) await OnSaved.InvokeAsync();
            }
        }

        private async Task Cancel()
        {
            if (OnCanceled.HasDelegate) await OnCanceled.InvokeAsync();
        }

        public async Task RefreshVariant()
        {
            if (_currentVariant != null && _currentVariant.Id != Guid.Empty)
            {
                var variant = await VariantService.GetVariantAsync(ProductId, _currentVariant.Id);
                if (variant is not null) _currentVariant = variant;
                StateHasChanged();
            }
        }
    }
}
