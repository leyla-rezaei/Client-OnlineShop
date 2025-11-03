using OnlineShop.Shared.Modules.Settings.Dto;
using System.Net.Http.Json;

namespace OnlineShop.Shared.Services
{

    public class SettingsService
    {
        private readonly HttpClient _http;

        public SettingsService(HttpClient http)
        {
            _http = http;
        }

        public async Task<IEnumerable<LanguageResponseDto>> GetLanguagesAsync(
            bool isRtl = false, bool onlyActive = true, CancellationToken ct = default)
        {
            var url = $"api/settings/languages?isRtl={isRtl}&onlyActive={onlyActive}";
            var response = await _http.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
                return Enumerable.Empty<LanguageResponseDto>();

            return await response.Content.ReadFromJsonAsync<IEnumerable<LanguageResponseDto>>(cancellationToken: ct)
                   ?? Enumerable.Empty<LanguageResponseDto>();
        }
    }
}