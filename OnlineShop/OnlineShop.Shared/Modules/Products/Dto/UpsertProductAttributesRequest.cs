using System.Text.Json;


namespace OnlineShop.Shared.Modules.Products.Dto
{
    public class UpsertProductAttributesRequest
    {
        public List<UpsertProductAttributeItem> Attributes { get; set; }
    }

    public sealed record UpsertProductAttributeItem(
        Guid? Id,
        string Key,
        string? DataType,
        string? Unit,
        JsonElement? Value,
        List<UpsertProductAttributeLocalizationItem> Localizations);

    public sealed record UpsertProductAttributeLocalizationItem(
        string Culture,
        string DisplayName,
        string? UnitDisplayName,
        string? Description);
}
