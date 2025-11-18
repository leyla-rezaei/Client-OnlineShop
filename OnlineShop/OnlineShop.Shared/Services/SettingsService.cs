using OnlineShop.Shared.Modules.Settings.Dto;
using OnlineShop.Shared.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OnlineShop.Shared.Services
{
    public class SettingsService
    {
        private readonly HttpClientHelper _helper;

        public SettingsService(HttpClientHelper helper)
        {
            _helper = helper;
        }

        public async Task<IEnumerable<LanguageResponseDto>> GetLanguagesAsync(
        bool? isRtl = null, bool? onlyActive = null, CancellationToken ct = default)
        {
            var query = new Dictionary<string, string>();

            if (isRtl.HasValue) query["isRtl"] = isRtl.Value.ToString();
            if (onlyActive.HasValue) query["onlyActive"] = onlyActive.Value.ToString();

            return await _helper.Get<IEnumerable<LanguageResponseDto>>("settings/languages", query, ct)
                   ?? Enumerable.Empty<LanguageResponseDto>();
        }

    }
}
