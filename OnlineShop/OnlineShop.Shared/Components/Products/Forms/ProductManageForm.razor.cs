using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Components.Products.Forms.Parts;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.Dto;
using OnlineShop.Shared.Modules.Products.ViewModels;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Services.Common;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop.Shared.Components.Products.Forms
{
    public partial class ProductManageForm
    {
        [Parameter] public Guid? ProductId { get; set; }
        [Parameter] public EventCallback OnSaved { get; set; }

        [Inject] private SettingsService SettingsService { get; set; } = default!;
        [Inject] private LanguageSelectionCoordinator LanguageCoordinator { get; set; } = default!;
        [Inject] private ProductsService ProductsService { get; set; } = default!;


        private MudForm Form = default!;
        private UpdateProductRequest Model { get; set; } = new();
        private List<Guid> SelectedCategoryIds { get; set; } = new();
        private List<BrandBrifResponseDto> Brands { get; set; } = new();

        // Languages
        protected List<LanguageOption> AvailableLanguages { get; set; } = new();
        protected string DefaultLanguage { get; set; } = "en-US";

        private ProductFormViewModel ProductViewModel { get; set; } = default!;


        // Component references
        private ProductAttributesField? _attributesFieldRef;
        private ProductMediaField? _mediaFieldRef;
        private ProductCategoriesField? _categoriesFieldRef;
        private ProductLocalizationField? _localizationFieldRef;


        public async Task InitializeAsync()
        {
            // Load languages
            var langResult = await SettingsService.GetLanguagesAsync();
            AvailableLanguages = langResult.Items
                .Select(l => new LanguageOption(l.Id, l.Name))
                .ToList();
            DefaultLanguage = AvailableLanguages.FirstOrDefault()?.Code ?? "en-US";

            // Initialize ViewModel
            ProductViewModel = new ProductFormViewModel(LanguageCoordinator);
            await ProductViewModel.InitializeAsync(AvailableLanguages);


            if (ProductId.HasValue)
            {
                var product = await ProductsService.GetProductAsync(ProductId.Value, DefaultLanguage);
                if (product != null)
                {
                    Model = new UpdateProductRequest
                    {
                        Id = product.Id,
                        Code = product.Code,
                        BrandId = product.BrandId,
                        IsVisible = product.IsVisible,
                        Status = product.Status
                    };

                    SelectedCategoryIds = product.Categories.Select(c => c.Id).ToList();

                    // Populate ViewModel with localizations
                    foreach (var loc in product.Localizations)
                    {
                        ProductViewModel.SetTitle(loc.Locale, loc.Title ?? "");
                        ProductViewModel.SetSlug(loc.Locale, loc.Slug ?? "");
                        ProductViewModel.SetSubtitle(loc.Locale, loc.Subtitle ?? "");
                        ProductViewModel.SetDescription(loc.Locale, loc.Description ?? "");
                    }
                }
            }
            await ProductViewModel.InitializeAsync(AvailableLanguages);

            // Initialize localization field if ref exists
            //if (_localizationFieldRef != null)
            //    await _localizationFieldRef.InitializeAsync();
        }

        public async Task SaveAsync()
        {
            await Form.Validate();
            if (!Form.IsValid) return;

            _categoriesFieldRef?.SyncSelectedCategories();

            // Upsert localization items from ViewModel
            var localizationItems = AvailableLanguages.Select(lang =>
                new UpsertProductLocalizationRequestItem(
                    Culture: lang.Code,
                    Title: ProductViewModel.TitleDict.GetValueOrDefault(lang.Code, ""),
                    Slug: ProductViewModel.SlugDict.GetValueOrDefault(lang.Code, ""),
                    Subtitle: ProductViewModel.SubtitleDict.GetValueOrDefault(lang.Code, ""),
                    Description: ProductViewModel.DescriptionDict.GetValueOrDefault(lang.Code, ""),
                    Seo: null
                )).ToList();

            if (ProductId.HasValue)
            {
                await ProductsService.UpdateProductAsync(Model);

                if (_attributesFieldRef != null)
                {
                    var attrRequest = _attributesFieldRef.ToRequest();
                    await ProductsService.UpsertProductAttributesAsync(ProductId.Value, attrRequest);
                }
            }
            else
            {
                var createRequest = new CreateProductRequest(
                    DefaultLanguage,
                    Model.Code,
                    Model.BrandId,
                    SelectedCategoryIds,
                    localizationItems
                );

                ProductId = await ProductsService.CreateProductAsync(createRequest);

                if (_attributesFieldRef != null)
                {
                    var attrRequest = _attributesFieldRef.ToRequest();
                    await ProductsService.UpsertProductAttributesAsync(ProductId.Value, attrRequest);
                }
            }

            if (_mediaFieldRef != null)
                await _mediaFieldRef.ReorderMediaAsync();

            if (OnSaved.HasDelegate)
                await OnSaved.InvokeAsync();
        }
    }
}
