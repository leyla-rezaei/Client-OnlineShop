namespace OnlineShop.Shared.Modules.Products.Dto.Contracts
{

    public sealed record MediaListItemDto(Guid Id, Guid ProductId, string Url, string MediaType, bool IsPrimary, int SortOrder, string? Alt, string? Caption);
    public sealed record AddMediaRequest(Guid ProductId, string Url, string MediaType, bool IsPrimary, int SortOrder, string? Alt, string? Caption);
    public class ReorderMediaRequest 
    {
        public Guid ProductId { get; set; }
        public  List<Guid>? OrderedIds { get; set; }
    } 
    public sealed record AssignCategoriesRequest(Guid ProductId, List<Guid> CategoryIds);
}
