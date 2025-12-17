using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.Enums;

namespace OnlineShop.Shared.Modules.Products.Dto
{
    public class SearchProductsRequestDto : BaseListRequestDto
    {
        public string Culture { get; set; }
        public string? Term { get; set; }
        public ProductStatus? Status { get; set; }
        public bool? IsVisible { get; set; }
        public Guid? BrandId { get; set; }
        public Guid? CategoryId { get; set; }
    }
}
