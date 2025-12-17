using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Components.Products.Forms.Parts;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.Dto;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Modules.Products.Dto.ValueObjects;
using OnlineShop.Shared.Modules.Products.Enums;
using OnlineShop.Shared.Modules.Products.ViewModels;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Services.Common;
using OnlineShop.Shared.Services.Products;
using System.Text.Json;

namespace OnlineShop.Shared.Components.Products.Dialogs
{
    public partial class ProductFormDialog : IDisposable
    {
        [Inject] private SettingsService SettingsService { get; set; } = default!;
        [Inject] private ProductsService ProductsService { get; set; } = default!;
        [Inject] private ProductMediaCategoriesService MediaCategoriesService { get; set; } = default!;
        [Inject] private LanguageSelectionCoordinator LanguageCoordinator { get; set; } = default!;
        [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;
        [Parameter] public Guid? ProductId { get; set; }

        private ProductFormViewModel vm = default!;
        private string? ProductCode;
        private Guid? BrandId;
        private ProductStatus Status = ProductStatus.Draft;
        private bool IsVisible = true;
        private List<Guid> SelectedCategories = new();
        private List<ProductAttributeViewModel> AttributeViewModels { get; set; } = new();

        private ProductMediaField? _mediaFieldRef;
        private ProductAttributesField? _attributesFieldRef;
        private List<BrandBrifResponseDto> Brands = new();

        private List<ProductLocalizationDto> originalLocalizations = new();
        private List<LanguageOption> languageOptions = new();

        protected override async Task OnInitializedAsync()
        {
            vm = new ProductFormViewModel(LanguageCoordinator);
            vm.StateChanged += StateHasChanged;

            var langs = await SettingsService.GetLanguagesAsync();
            languageOptions = langs.Items.Select(l => new LanguageOption(l.Id, l.Name)).ToList();
            if (!languageOptions.Any())
                languageOptions.Add(new LanguageOption("en-US", "English"));

            await vm.InitializeAsync(languageOptions);

            if (ProductId.HasValue)
                await LoadProductAsync(ProductId.Value);
        }

        private async Task LoadProductAsync(Guid productId)
        {
            var product = await ProductsService.GetProductAsync(productId, vm.SelectedLanguage);
            if (product == null) return;

            ProductCode = product.Code;
            BrandId = product.BrandId;
            Status = product.Status;
            IsVisible = product.IsVisible;
            SelectedCategories = product.Categories.Select(c => c.Id).ToList();

            originalLocalizations = product.Localizations.ToList();

            //populate vm for all languages
            foreach (var loc in product.Localizations)
            {
                vm.SetTitle(loc.Locale, loc.Title ?? "");
                vm.SetSubtitle(loc.Locale, loc.Subtitle ?? "");
                vm.SetSlug(loc.Locale, loc.Slug ?? "");
                vm.SetDescription(loc.Locale, loc.Description ?? "");
                vm.SetSeoTitle(loc.Locale, loc.Seo?.MetaTitle ?? "");
                vm.SetSeoDescription(loc.Locale, loc.Seo?.MetaDescription ?? "");
            }

            //set active language
            var activeLang = product.Localizations
                .Select(l => l.Locale)
                .FirstOrDefault(code => languageOptions.Any(l => l.Code == code))
                ?? languageOptions.First().Code;

            await LanguageCoordinator.SetLanguageAsync(activeLang);

            //attributes
            AttributeViewModels = product.Attributes.Select(a => new ProductAttributeViewModel(LanguageCoordinator)
            {
                Id = a.Id,
                Key = a.Key,
                DataType = a.DataType,
                Unit = a.Unit,
                Value = a.Value?.RootElement ?? JsonDocument.Parse("\"\"").RootElement
            }).ToList();

            foreach (var vmAttr in AttributeViewModels)
            {
                var original = product.Attributes.First(a => a.Key == vmAttr.Key);
                foreach (var loc in original.Localizations)
                    _ = vmAttr.GetLocalization(loc.Locale);
            }
        }

        private List<UpsertProductLocalizationRequestItem> MergeLocalizations()
        {
            var vmValues = vm.GetValues();
            var result = new List<UpsertProductLocalizationRequestItem>();

            foreach (var lang in languageOptions)
            {
                var fromVm = vmValues.FirstOrDefault(v => v.Culture == lang.Code);
                var fromDb = originalLocalizations.FirstOrDefault(v => v.Locale == lang.Code);

                if (fromVm == null && fromDb == null) continue;

                var seo = SeoData.Default with
                {
                    MetaTitle = !string.IsNullOrWhiteSpace(fromVm?.Seo?.MetaTitle)
                        ? fromVm!.Seo!.MetaTitle
                        : fromDb?.Seo?.MetaTitle,
                    MetaDescription = !string.IsNullOrWhiteSpace(fromVm?.Seo?.MetaDescription)
                        ? fromVm!.Seo!.MetaDescription
                        : fromDb?.Seo?.MetaDescription
                };

                result.Add(new UpsertProductLocalizationRequestItem(
                    lang.Code,
                    !string.IsNullOrWhiteSpace(fromVm?.Title) ? fromVm!.Title : fromDb?.Title ?? string.Empty,
                    !string.IsNullOrWhiteSpace(fromVm?.Slug) ? fromVm!.Slug : fromDb?.Slug ?? string.Empty,
                    !string.IsNullOrWhiteSpace(fromVm?.Subtitle) ? fromVm!.Subtitle : fromDb?.Subtitle ?? string.Empty,
                    !string.IsNullOrWhiteSpace(fromVm?.Description) ? fromVm!.Description : fromDb?.Description ?? string.Empty,
                    seo
                ));
            }

            return result;
        }

        private async Task SaveAsync()
        {
            var mergedLocalizations = MergeLocalizations();
            if (ProductId.HasValue)
            {
                var updateRequest = new UpdateProductRequest
                {
                    Id = ProductId.Value,
                    Code = ProductCode,
                    BrandId = BrandId,
                    Status = Status,
                    IsVisible = IsVisible
                };
                await ProductsService.UpdateProductAsync(updateRequest);

                await MediaCategoriesService.AssignCategoriesAsync(ProductId.Value, new AssignCategoriesRequest(ProductId.Value, SelectedCategories));

                foreach (var loc in mergedLocalizations)
                {
                    await ProductsService.UpsertProductLocalizationAsync(ProductId.Value, loc);
                }

                if (_attributesFieldRef != null)
                    await ProductsService.UpsertProductAttributesAsync(ProductId.Value, _attributesFieldRef.ToRequest());

                if (_mediaFieldRef != null)
                    await MediaCategoriesService.ReorderMediaAsync(ProductId.Value, new ReorderMediaRequest
                    {
                        ProductId = ProductId.Value,
                        OrderedIds = _mediaFieldRef.GetOrderedIds()
                    });
            }
            else
            {
                var createRequest = new CreateProductRequest(
                    vm.SelectedLanguage,
                    ProductCode,
                    BrandId,
                    SelectedCategories,
                    mergedLocalizations
                );

                ProductId = await ProductsService.CreateProductAsync(createRequest);

                if (ProductId.HasValue)
                {
                    if (_attributesFieldRef != null)
                        await ProductsService.UpsertProductAttributesAsync(ProductId.Value, _attributesFieldRef.ToRequest());

                    if (_mediaFieldRef != null)
                        await MediaCategoriesService.ReorderMediaAsync(ProductId.Value, new ReorderMediaRequest
                        {
                            ProductId = ProductId.Value,
                            OrderedIds = _mediaFieldRef.GetOrderedIds()
                        });
                }
            }

            MudDialog.Close(DialogResult.Ok(true));
        }

        private async Task<Guid?> UpsertOptionAsync(UpsertOptionRequest request)
        {
            if (!ProductId.HasValue) return null;
            return await ProductsService.UpsertOptionAsync(ProductId.Value, request);
        }

        private async Task CreateOrUpdateOptionAsync()
        {
            if (!ProductId.HasValue) return;

            var request = new UpsertOptionRequest(
                ProductId.Value,
                "OptionKey",
                null,
                0,
                new List<UpsertOptionValueItem>()
            );

            await UpsertOptionAsync(request);
        }

        private async Task LoadOptionAsync()
        {
            if (!ProductId.HasValue) return;
            await GetOptionAsync(Guid.Empty);
        }

        private async Task<OptionDetailDto?> GetOptionAsync(Guid optionId)
        {
            if (!ProductId.HasValue) return null;
            return await ProductsService.GetOptionAsync(ProductId.Value, optionId);
        }

        private void Cancel() => MudDialog.Cancel();

        public void Dispose()
        {
            vm.StateChanged -= StateHasChanged;
            vm.Dispose();
        }
    }
}
