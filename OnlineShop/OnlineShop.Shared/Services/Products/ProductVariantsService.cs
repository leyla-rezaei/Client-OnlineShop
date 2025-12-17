using System.Threading.Tasks;
using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Services.Products
{
    public class ProductVariantsService
    {
        private readonly HttpClientHelper _helper;

        public ProductVariantsService(HttpClientHelper helper) => _helper = helper;

        #region Variants

        // GET: List Variants
        public async Task<List<VariantListItemDto>> ListVariantsAsync(Guid productId)
            => await _helper.Get<List<VariantListItemDto>>(
                   $"products/{productId}/variants") ?? new();

        // GET: Variant detail
        public async Task<VariantDetailDto?> GetVariantAsync(Guid productId, Guid variantId)
            => await _helper.GetSingle<VariantDetailDto>(
                $"products/{productId}/variants/{variantId}");

        // POST: Create variant
        public async Task<Guid?> CreateVariantAsync(Guid productId, CreateVariantRequest request)
            => await _helper.Post<Guid?>(
                $"products/{productId}/variants", request);

        // PUT: Update variant
        public async Task<bool> UpdateVariantAsync(Guid productId, Guid variantId, UpdateVariantRequest request)
            => await _helper.Put(
                $"products/{productId}/variants/{variantId}", request);

        // POST: Set variant activation (QueryString)
        public async Task<bool> SetVariantActivationAsync(Guid productId, Guid variantId, bool isActive)
            => await _helper.Post(
                $"products/{productId}/variants/{variantId}/activation?isActive={isActive}");

        // DELETE: Remove variant
        public async Task<bool> RemoveVariantAsync(Guid productId, Guid variantId)
            => await _helper.Delete(
                $"products/{productId}/variants/{variantId}");

        #endregion

        #region Prices

        // POST: Upsert price
        public async Task<Guid?> UpsertPriceAsync(Guid productId, Guid variantId, UpsertPriceRequest request)
            => await _helper.Post<Guid?>(
                $"products/{productId}/variants/{variantId}/prices", request);

        // DELETE: Remove price
        public async Task<bool> RemovePriceAsync(Guid productId, Guid variantId, Guid priceId)
            => await _helper.Delete(
                $"products/{productId}/variants/{variantId}/prices/{priceId}");

        #endregion

        #region Options

        // POST: Upsert variant option
        public async Task<bool> UpsertVariantOptionAsync(Guid productId, Guid variantId, VariantOptionUpsertItem request)
            => await _helper.Post(
                $"products/{productId}/variants/{variantId}/options", request);

        // PUT: Upsert option by optionId
        public async Task<bool> UpsertVariantOptionByOptionAsync(Guid productId, Guid variantId, Guid optionId, Guid valueId)
            => await _helper.Put(
                $"products/{productId}/variants/{variantId}/options/{optionId}", valueId);

        // DELETE: Remove variant option
        public async Task<bool> RemoveVariantOptionAsync(Guid productId, Guid variantId, Guid optionId)
            => await _helper.Delete(
                $"products/{productId}/variants/{variantId}/options/{optionId}");

        #endregion

        #region Localizations

        // POST: Upsert multiple localizations
        public async Task<bool> UpsertVariantLocalizationsAsync(Guid productId, Guid variantId, List<VariantLocalizationUpsertItem> request)
            => await _helper.Post(
                $"products/{productId}/variants/{variantId}/localizations", request);

        // DELETE: Remove one localization
        public async Task<bool> RemoveVariantLocalizationAsync(Guid productId, Guid variantId, string culture)
            => await _helper.Delete(
                $"products/{productId}/variants/{variantId}/localizations/{culture}");

        #endregion

        #region SupplierOffers

        // POST: Upsert supplier offer
        public async Task<Guid?> UpsertSupplierOfferAsync(Guid productId, Guid variantId, UpsertSupplierOfferRequest request)
            => await _helper.Post<Guid?>(
                $"products/{productId}/variants/{variantId}/supplier-offers", request);

        // DELETE: Remove supplier offer
        public async Task<bool> RemoveSupplierOfferAsync(Guid productId, Guid variantId, Guid offerId)
            => await _helper.Delete(
                $"products/{productId}/variants/{variantId}/supplier-offers/{offerId}");

        #endregion

        #region Stock

        // POST: Upsert stock item
        public async Task<Guid?> UpsertStockAsync(Guid productId, Guid variantId, UpsertStockItemRequest request)
            => await _helper.Post<Guid?>(
                $"products/{productId}/variants/{variantId}/stock", request);

        #endregion
    }
}


