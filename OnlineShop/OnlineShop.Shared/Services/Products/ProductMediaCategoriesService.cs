using OnlineShop.Shared.Modules.Products.Dto.Contracts;
using OnlineShop.Shared.Services.Common;
namespace OnlineShop.Shared.Services.Products
{
    public class ProductMediaCategoriesService
    {
        private readonly HttpClientHelper _helper;

        public ProductMediaCategoriesService(HttpClientHelper helper) => _helper = helper;


        #region Media
        public async Task<List<MediaListItemDto>> ListMediaAsync(Guid productId)
            => await _helper.Get<List<MediaListItemDto>>($"products/{productId}/media") ?? new();

        public async Task<Guid?> AddMediaAsync(Guid productId, AddMediaRequest request)
            => await _helper.Post<Guid?>($"products/{productId}/media", request);

        public async Task<bool> RemoveMediaAsync(Guid productId, Guid mediaId)
            => await _helper.Delete($"products/{productId}/media/{mediaId}");

        public async Task<bool> ReorderMediaAsync(Guid productId, ReorderMediaRequest request)
            => await _helper.Post($"products/{productId}/media/reorder", request);

        #endregion

        #region Categories

        public async Task<bool> AssignCategoriesAsync(Guid productId, AssignCategoriesRequest request)
            => await _helper.Post($"products/{productId}/categories", request);

        #endregion
    }

}
