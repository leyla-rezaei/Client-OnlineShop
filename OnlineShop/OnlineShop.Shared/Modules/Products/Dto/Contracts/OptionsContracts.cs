namespace OnlineShop.Shared.Modules.Products.Dto.Contracts
{
    public sealed record OptionListItemDto(Guid Id, Guid ProductId, string Name, string? DisplayName, int SortOrder);
    public sealed record OptionValueDto(Guid Id, string Value, string? DisplayValue, int SortOrder);
    public sealed record OptionDetailDto(Guid Id, Guid ProductId, string Name, string? DisplayName, int SortOrder, IReadOnlyList<OptionValueDto> Values);


    public sealed record UpsertOptionRequest(
        Guid ProductId,
        string Name,
        string? DisplayName,
        int SortOrder,
        List<UpsertOptionValueItem> Values
    );
    public sealed record UpsertOptionValueItem(Guid? Id, string Value, string? DisplayValue, int SortOrder);
}
