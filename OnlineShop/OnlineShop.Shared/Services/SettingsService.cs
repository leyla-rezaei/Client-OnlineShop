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
            var url = $"settings/languages?isRtl={isRtl}&onlyActive={onlyActive}";
            var response = await _http.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
                return Enumerable.Empty<LanguageResponseDto>();

            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return await response.Content.ReadFromJsonAsync<IEnumerable<LanguageResponseDto>>(options, ct)
                   ?? Enumerable.Empty<LanguageResponseDto>();
        }

    }
}