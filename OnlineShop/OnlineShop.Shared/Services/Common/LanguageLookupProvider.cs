using OnlineShop.Shared.Components.Common;
using OnlineShop.Shared.Services;
using static OnlineShop.Shared.Modules.Common.FilterModels;

namespace OnlineShop.Shared.Services.Common
{
   

    public class LanguageLookupProvider : IFilterLookupProvider
    {
        private readonly SettingsService _settings;

        public LanguageLookupProvider(SettingsService settings)
        {
            _settings = settings;
        }

        public async Task<List<FilterOption>> GetOptionsAsync()
        {
            var list = await _settings.GetLanguagesAsync();

            return list.Items
                .Select(x => new FilterOption(x.Id, x.Name))
                .ToList();
        }
    }

}
