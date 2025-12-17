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

            var langsPaged = await SettingsService.GetLanguagesAsync();
            Languages = langsPaged.Items
                .Select(l => new LanguageOption(l.Id, l.Name))
                .ToList();

            await ViewModel.InitializeAsync(Languages);

            await LoadLocalizations();
        }

        private async Task LoadLocalizations()
        {
            if (VariantId == Guid.Empty) return;

            var variant = await VariantService.GetVariantAsync(ProductId, VariantId);

            if (variant?.Options != null)
            {
                foreach (var option in variant.Options)
                {
                    ViewModel.SetDisplayName(ViewModel.SelectedLanguage, option.OptionName);
                }
            }
        }

        /// <summary>
        /// هر تغییری در فیلدها → آپدیت/حذف اتوماتیک
        /// </summary>
        private async Task OnLocalizationChanged(Dictionary<string, string>? dict)
        {
            if (dict is null || VariantId == Guid.Empty)
                return;

            // تمام فرهنگ‌ها را بررسی می‌کنیم
            foreach (var (culture, value) in dict)
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    // حذف
                    ViewModel.RemoveLocalization(culture);
                    await VariantService.RemoveVariantLocalizationAsync(ProductId, VariantId, culture);
                }
                else
                {
                    // افزودن / آپدیت
                    ViewModel.SetDisplayName(culture, value);
                }
            }

            // ذخیره تمام موارد
            var items = ViewModel.Localizations.Values.ToList();
            await VariantService.UpsertVariantLocalizationsAsync(ProductId, VariantId, items);

            // اطلاع‌رسانی اگر لازم باشد
            if (OnChanged.HasDelegate)
                await OnChanged.InvokeAsync();
        }
    }
}
