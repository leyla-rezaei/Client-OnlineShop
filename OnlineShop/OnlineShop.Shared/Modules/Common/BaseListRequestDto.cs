namespace OnlineShop.Shared.Modules.Common
{
    public abstract class BaseListRequestDto(
     int Page = 1,
     int PageSize = 10)
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    };
}
