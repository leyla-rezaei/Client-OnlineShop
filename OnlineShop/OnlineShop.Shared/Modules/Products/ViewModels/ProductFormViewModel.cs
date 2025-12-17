using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.Dto;
using OnlineShop.Shared.Modules.Products.Dto.ValueObjects;
using OnlineShop.Shared.Services.Common;
using System.Collections.Generic;

namespace OnlineShop.Shared.Modules.Products.ViewModels
{
    public class ProductFormViewModel : LocalizableViewModelBase<UpsertProductLocalizationRequestItem>
    {
        public ProductFormViewModel(LanguageSelectionCoordinator coordinator)
            : base(coordinator) { }

        // Implement the abstract method to create an empty Localization
        protected override UpsertProductLocalizationRequestItem CreateEmptyLocalization(string language)
        {
            return new UpsertProductLocalizationRequestItem(
                language,          // positional parameter
                "",                // title
                "",                // slug
                "",                // subtitle
                "",                // description
                SeoData.Default   // Use Default SEO record
            );
        }

        // Localization dictionaries for easy access
        public Dictionary<string, string> TitleDict
        {
            get => ExtractField(l => l.Title ?? "");
            set => ApplyFieldImmutable(value, (l, v) => l with { Title = v });
        }

        public Dictionary<string, string> SubtitleDict
        {
            get => ExtractField(l => l.Subtitle ?? "");
            set => ApplyFieldImmutable(value, (l, v) => l with { Subtitle = v });
        }

        public Dictionary<string, string> SlugDict
        {
            get => ExtractField(l => l.Slug ?? "");
            set => ApplyFieldImmutable(value, (l, v) => l with { Slug = v });
        }

        public Dictionary<string, string> DescriptionDict
        {
            get => ExtractField(l => l.Description ?? "");
            set => ApplyFieldImmutable(value, (l, v) => l with { Description = v });
        }

        public Dictionary<string, string> SeoTitleDict
        {
            get => ExtractField(l => l.Seo?.MetaTitle ?? "");
            set => ApplyFieldImmutable(value, (l, v) => l with
            {
                Seo = l.Seo != null ? l.Seo with { MetaTitle = v } : SeoData.Default with { MetaTitle = v }
            });
        }

        public Dictionary<string, string> SeoDescriptionDict
        {
            get => ExtractField(l => l.Seo?.MetaDescription ?? "");
            set => ApplyFieldImmutable(value, (l, v) => l with
            {
                Seo = l.Seo != null ? l.Seo with { MetaDescription = v } : SeoData.Default with { MetaDescription = v }
            });
        }

        // Get all localization values
        public IEnumerable<UpsertProductLocalizationRequestItem> GetValues() => Localizations.Values;

        // Helper methods for setting one by one
        public void SetTitle(string lang, string? value) => ApplyFieldImmutable(
            new Dictionary<string, string> { { lang, value ?? "" } },
            (l, v) => l with { Title = v });

        public void SetSubtitle(string lang, string? value) => ApplyFieldImmutable(
            new Dictionary<string, string> { { lang, value ?? "" } },
            (l, v) => l with { Subtitle = v });

        public void SetSlug(string lang, string? value) => ApplyFieldImmutable(
            new Dictionary<string, string> { { lang, value ?? "" } },
            (l, v) => l with { Slug = v });

        public void SetDescription(string lang, string? value) => ApplyFieldImmutable(
            new Dictionary<string, string> { { lang, value ?? "" } },
            (l, v) => l with { Description = v });

        public void SetSeoTitle(string lang, string? value) => ApplyFieldImmutable(
            new Dictionary<string, string> { { lang, value ?? "" } },
            (l, v) => l with { Seo = l.Seo != null ? l.Seo with { MetaTitle = v } : SeoData.Default with { MetaTitle = v } });

        public void SetSeoDescription(string lang, string? value) => ApplyFieldImmutable(
            new Dictionary<string, string> { { lang, value ?? "" } },
            (l, v) => l with { Seo = l.Seo != null ? l.Seo with { MetaDescription = v } : SeoData.Default with { MetaDescription = v } });
    }
}
