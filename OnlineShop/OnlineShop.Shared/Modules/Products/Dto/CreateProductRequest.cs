namespace OnlineShop.Shared.Modules.Products.Dto
{
    public sealed record CreateProductRequest(
     string DefaultLocale,
     string? Code,
     Guid? BrandId,
     List<Guid> Categories,
     List<UpsertProductLocalizationRequestItem> Localizations
 );
}
