using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.Dto;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Services.Products
{
    public class ProductsService
    {
        private readonly HttpClientHelper _helper;

        public ProductsService(HttpClientHelper helper) => _helper = helper;

        #region Search & Basic CRUD

        // GET: /api/products/search
        public async Task<PagedResult<ProductListItemDto>> SearchProductsAsync(SearchProductsRequestDto request)
        {
            var queryParams = new Dictionary<string, string>();

            if (!string.IsNullOrWhiteSpace(request.Culture))
                queryParams["culture"] = request.Culture;
            if (!string.IsNullOrWhiteSpace(request.Term))
                queryParams["term"] = request.Term;
            if (request.Status.HasValue)
                queryParams["status"] = ((int)request.Status.Value).ToString();
            if (request.IsVisible.HasValue)
                queryParams["isVisible"] = request.IsVisible.Value.ToString();
            if (request.BrandId.HasValue)
                queryParams["brandId"] = request.BrandId.Value.ToString();
            if (request.CategoryId.HasValue)
                queryParams["categoryId"] = request.CategoryId.Value.ToString();

            return await _helper.GetList<ProductListItemDto>(
                "products/search",
                request.Page,
                request.PageSize,
                queryParams);
        }

        // GET: /api/products/{id}?culture=xx
        public async Task<ProductDetailDto?> GetProductAsync(Guid id, string culture)
            => await _helper.GetSingle<ProductDetailDto>(
                $"products/{id}",
                new Dictionary<string, string> { ["culture"] = culture });

        // POST: /api/products
        public async Task<Guid?> CreateProductAsync(CreateProductRequest request)
            => await _helper.Post<Guid?>("products", request);

        // PUT: /api/products
        public async Task<bool> UpdateProductAsync(UpdateProductRequest request)
            => await _helper.Put("products", request);

        #endregion

        #region Publish & Visibility

        // POST: /api/products/{id}/publish
        public async Task<bool> PublishProductAsync(Guid id)
            => await _helper.Post($"products/{id}/publish", body: null);

        // POST: /api/products/{id}/visibility?visible=...
        public async Task<bool> ToggleProductVisibilityAsync(Guid id, bool visible)
            => await _helper.Post($"products/{id}/visibility?visible={visible}", body: null);

        #endregion

        #region Localizations

        // POST: /api/products/{id}/localizations
        public async Task<bool> UpsertProductLocalizationAsync(Guid id, UpsertProductLocalizationRequestItem localization)
            => await _helper.Post($"products/{id}/localizations", localization);

        // DELETE: /api/products/{id}/localizations/{locale}
        public async Task<bool> RemoveProductLocalizationAsync(Guid id, string locale)
            => await _helper.Delete($"products/{id}/localizations/{locale}");

        #endregion

        #region Attributes

        // POST: /api/products/{productId}/attributes
        public async Task<bool> UpsertProductAttributesAsync(Guid productId, UpsertProductAttributesRequest request)
            => await _helper.Post($"products/{productId}/attributes", request);

        #endregion

        #region Options

        // POST: /api/products/{productId}/options
        public async Task<Guid?> UpsertOptionAsync(Guid productId, UpsertOptionRequest request)
            => await _helper.Post<Guid?>(
                $"products/{productId}/options",
                request);

        // GET: /api/products/{productId}/options/{optionId}
        // (کنترلر ورودی productId را بررسی نمی‌کند اما مسیر باید درست ارسال شود)
        public async Task<OptionDetailDto?> GetOptionAsync(Guid productId, Guid optionId)
            => await _helper.GetSingle<OptionDetailDto>(
                $"products/{productId}/options/{optionId}");

        #endregion
    }
}



