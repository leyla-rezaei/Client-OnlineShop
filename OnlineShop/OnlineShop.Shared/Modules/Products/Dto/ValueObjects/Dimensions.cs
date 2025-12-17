namespace OnlineShop.Shared.Modules.Products.Dto.ValueObjects
{
    public sealed record Dimensions(
     decimal? Weight,
     decimal? Length,
     decimal? Width,
     decimal? Height,
     string? WeightUnit,
     string? DimensionUnit,
     decimal? Depth = null);
}
