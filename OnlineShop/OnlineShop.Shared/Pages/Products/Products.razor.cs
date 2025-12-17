using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Components.Products.Dialogs;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.Dto;
using OnlineShop.Shared.Modules.Products.Enums;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Services.Common;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop.Shared.Pages.Products;

public partial class Products
{
    [Inject] ProductsService ProductsService { get; set; } = default!;
    [Inject] SettingsService SettingsService { get; set; } = default!;
    [Inject] IDialogService DialogService { get; set; } = default!;
    [Inject] IFilterService FilterService { get; set; } = default!;

    private List<ProductListItemDto> _products = new();
    private int _page = 0;
    private int _pageSize = 10;
    private int _totalItems = 0;
    private SearchProductsRequestDto filter = new();
    private string _searchTerm = "";
    private ProductStatus? _statusFilter = null;
    private bool? _showVisibleOnly = null;
    private List<LanguageOption> languages = new();
    private string selectedLanguage = "en-US";

    protected override async Task OnInitializedAsync()
    {
        var langs = await SettingsService.GetLanguagesAsync();
        languages = langs.Items.Select(l => new LanguageOption(l.Id, l.Name)).ToList();
        await LoadProducts();
    }

    private async Task LoadProducts()
    {
        filter.Page = _page + 1;
        filter.PageSize = _pageSize;
        filter.Term = string.IsNullOrWhiteSpace(_searchTerm) ? filter.Term : _searchTerm;
        filter.Status = _statusFilter ?? filter.Status;
        filter.IsVisible = _showVisibleOnly ?? filter.IsVisible;
        filter.Culture = selectedLanguage;

        var res = await ProductsService.SearchProductsAsync(filter);
        _products = res.Items.ToList();
        _totalItems = res.Total;
    }

    private async Task CreateProduct() => await ShowDialog(null, "Create Product");
    private async Task EditProduct(ProductListItemDto item) => await ShowDialog(item.Id, "Edit Product");

    private async Task ShowDialog(Guid? productId, string title)
    {
        var p = new DialogParameters { ["ProductId"] = productId };
        var dialog = await DialogService.ShowAsync<ProductManageDialog>(title, p,
            new DialogOptions { FullWidth = true, MaxWidth = MaxWidth.Large });
        if (!(await dialog.Result).Canceled)
            await LoadProducts();
    }

    private async Task ManageMedia(ProductListItemDto item)
        => await DialogService.ShowAsync<ProductFormDialog>("Manage Media", new DialogParameters { ["ProductId"] = item.Id },
            new DialogOptions { FullWidth = true, MaxWidth = MaxWidth.Large });

    private async Task ManageAttributes(ProductListItemDto item)
        => await DialogService.ShowAsync<ProductFormDialog>("Manage Attributes", new DialogParameters { ["ProductId"] = item.Id },
            new DialogOptions { FullWidth = true, MaxWidth = MaxWidth.Large });

    private async Task ManageCategories(ProductListItemDto item)
        => await DialogService.ShowAsync<ProductFormDialog>("Manage Categories", new DialogParameters { ["ProductId"] = item.Id },
            new DialogOptions { FullWidth = true, MaxWidth = MaxWidth.Large });

    private async Task Publish(Guid id)
    {
        await ProductsService.PublishProductAsync(id);
        await LoadProducts();
    }

    private async Task RemoveProduct(Guid id)
    {
        await ProductsService.ToggleProductVisibilityAsync(id, false);
        await LoadProducts();
    }

    private async Task OpenFilterDialog()
    {
        var result = await FilterService.OpenFilterDialogAsync<SearchProductsRequestDto, SearchProductsRequestDto>
        (
            title: "Filter Products"
        );
        if (result != null)
        {
            filter = result;
            _page = 0;
            await LoadProducts();
        }
    }

    private async Task ClearFilters()
    {
        filter = new SearchProductsRequestDto();
        _searchTerm = "";
        _statusFilter = null;
        _showVisibleOnly = null;
        _page = 0;
        await LoadProducts();
    }

    private Color GetStatusColor(ProductStatus status) => status switch
    {
        ProductStatus.Draft => Color.Default,
        ProductStatus.InReview => Color.Warning,
        ProductStatus.Rejected => Color.Error,
        ProductStatus.Published => Color.Success,
        ProductStatus.Unpublished => Color.Info,
        ProductStatus.Private => Color.Secondary,
        ProductStatus.Archived => Color.Dark,
        _ => Color.Default
    };

    private string SplitCamel(string s) => string.Concat(s.Select((x, i) => (i > 0 && char.IsUpper(x)) ? " " + x : x.ToString()));
}
