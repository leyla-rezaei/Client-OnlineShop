using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.ViewModels;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Services.Common;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop.Shared.Components.Products.Forms.Parts
{
    public partial class VariantLocalization
    {
        [Parameter] public Guid ProductId { get; set; }
        [Parameter] public Guid VariantId { get; set; }
        [Parameter] public EventCallback OnChanged { get; set; }

        [Inject] private SettingsService SettingsService { get; set; } = default!;
        [Inject] private ProductVariantsService VariantService { get; set; } = default!;
        [Inject] private LanguageSelectionCoordinator LanguageCoordinator { get; set; } = default!;

        private VariantLocalizationViewModel ViewModel { get; set; } = default!;
        private List<LanguageOption> Languages { get; set; } = new();

        [Parameter] public Variant Variant { get; set; } = Variant.Outlined;

        protected override async Task OnInitializedAsync()
        {
            ViewModel = new VariantLocalizationViewModel(LanguageCoordinator);

            // Load all languages
            var langsPaged = await SettingsService.GetLanguagesAsync();
            Languages = langsPaged.Items
                                  .Select(l => new LanguageOption(l.Id, l.Name))
                                  .ToList();

            // Initialize ViewModel for all languages
            await ViewModel.InitializeAsync(Languages);

            await LoadLocalizations();
        }

        private async Task LoadLocalizations()
        {
            if (VariantId == Guid.Empty) return;

            var variant = await VariantService.GetVariantAsync(ProductId, VariantId);
            if (variant?.Options == null) return;

            foreach (var lang in Languages)
            {
                foreach (var option in variant.Options)
                {
                    ViewModel.SetDisplayName(lang.Code, option.OptionName ?? string.Empty);
                }
            }
        }

        /// <summary>
        /// Multilingual Text Field changes → Apply and Save
        /// </summary>
        private async Task OnLocalizationChanged(Dictionary<string, string>? dict)
        {
            if (dict == null || VariantId == Guid.Empty)
                return;

            foreach (var (culture, value) in dict)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    ViewModel.RemoveLocalization(culture);
                    await VariantService.RemoveVariantLocalizationAsync(ProductId, VariantId, culture);
                }
                else
                {
                    ViewModel.SetDisplayName(culture, value);
                }
            }

            var items = ViewModel.Localizations.Values.ToList();
            await VariantService.UpsertVariantLocalizationsAsync(ProductId, VariantId, items);

            if (OnChanged.HasDelegate)
                await OnChanged.InvokeAsync();
        }
    }
}
