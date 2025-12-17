using OnlineShop.Shared.Modules.Products.Enums;

namespace OnlineShop.Shared.Modules.Products.Dto
{
    public class UpdateProductRequest
    {
        public Guid Id { get; set; }
        public string? Code { get; set; }
        public Guid? BrandId { get; set; }
        public ProductStatus Status { get; set; } = ProductStatus.Draft;
        public bool IsVisible { get; set; } = true;

    }
}