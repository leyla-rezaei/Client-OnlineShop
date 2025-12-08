using static OnlineShop.Shared.Modules.Common.FilterModels;

namespace OnlineShop.Shared.Services.Common
{

    public interface IFilterService
    {
        Task<TResult?> OpenFilterDialogAsync<TDto, TResult>(
            Dictionary<string, List<FilterOption>>? lookups = null,
            string? title = null)
            where TResult : class, new();
    }
}
