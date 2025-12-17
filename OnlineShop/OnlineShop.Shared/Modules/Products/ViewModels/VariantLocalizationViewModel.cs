using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Modules.Products.ViewModels
{
        public class VariantLocalizationViewModel
            : LocalizableViewModelBase<VariantLocalizationUpsertItem>
        {
            public VariantLocalizationViewModel(LanguageSelectionCoordinator coordinator)
                : base(coordinator)
            {
            }

            protected override VariantLocalizationUpsertItem CreateEmptyLocalization(string language)
            {
                return new VariantLocalizationUpsertItem
                {
                    Culture = language,
                    DisplayName = ""
                };
            }

            // دسترسی راحت به DisplayName‌ها به صورت دیکشنری
            public Dictionary<string, string> DisplayNameDict
            {
                get => ExtractField(l => l.DisplayName ?? "");
                set => ApplyFieldImmutable(value, (l, v) => l with { DisplayName = v });
            }

            // متدهای کمکی
            public void SetDisplayName(string lang, string? value)
            {
                ApplyFieldImmutable(
                    new Dictionary<string, string> { { lang, value ?? "" } },
                    (l, v) => l with { DisplayName = v });
            }
        }
    }

