using static OnlineShop.Shared.Modules.Common.FilterModels;

namespace OnlineShop.Shared.Services.Common
{
    public interface IFilterLookupProvider
    {
        Task<List<FilterOption>> GetOptionsAsync();
    }
}
