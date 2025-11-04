using System.Net.Http.Json;
using Microsoft.AspNetCore.Components;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;

namespace OnlineShop.Shared.Services;

public class PartyService
{
    private readonly HttpClient _http;
    private readonly HttpClientHelper _helperMethodes;

    public PartyService(HttpClient http, HttpClientHelper helperMethodes)
    {
        _http = http;
        _helperMethodes = helperMethodes;
    }

    // Search Parties

    public async Task<PagedResult<PartyListItemDto>> SearchPartiesAsync(
        int page = 1, int pageSize = 20, string? term = null,
        PartyType? type = null, PartyRole? anyRole = null,
        bool? isActive = null, string lang = "en")
    {
        var filters = new Dictionary<string, string> {
            { "lang", "en-US" }
        };

        if (term is not null) filters.Add("term", term);
        //if (type is not  null) filters.Add("type", $"{}");

        var result = await _helperMethodes.GetList<PartyListItemDto>($"parties/search", 1, 10);
        return result;
    }

    //public async Task<(IEnumerable<PartyListItemDto> Items, int Total)> SearchPartiesAsync(
    //    int page = 1, int pageSize = 20, string? term = null,
    //    PartyType? type = null, PartyRole? anyRole = null,
    //    bool? isActive = null, string lang = "en")
    //{
    //    var query = $"api/parties/search?page={page}&pageSize={pageSize}&lang={lang}";
    //    if (!string.IsNullOrWhiteSpace(term)) query += $"&term={term}";
    //    if (type.HasValue) query += $"&type={type}";
    //    if (anyRole.HasValue) query += $"&anyRole={anyRole}";
    //    if (isActive.HasValue) query += $"&isActive={isActive}";

    //    var result = await _http.GetFromJsonAsync<PagedResult<PartyListItemDto>>(query);
    //    return (result?.Items ?? Enumerable.Empty<PartyListItemDto>(), result?.Total ?? 0);
    //}

    // Get Party Details
    public async Task<PartyDetailResponseDto?> GetPartyDetailsAsync(Guid partyId)
        //=> await _http.GetFromJsonAsync<PartyDetailResponseDto>($"api/parties/{partyId}");
        {
        return await _helperMethodes.GetSingle<PartyDetailResponseDto>($"parties/{partyId}");
    }

    // Create Party
    public async Task<Guid?> CreatePartyAsync(CreatePartyCommand command)
    {
        var response = await _http.PostAsJsonAsync("api/parties", command);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<Guid>();
    }

    // Update Party
    public async Task<bool> UpdatePartyAsync(Guid partyId, UpdatePartyCommand command)
    {
        var response = await _http.PutAsJsonAsync($"api/parties/{partyId}", command);
        return response.IsSuccessStatusCode;
    }

    // Archive Party
    public async Task<bool> ArchivePartyAsync(Guid partyId)
    {
        var response = await _http.PostAsync($"api/parties/{partyId}/archive", null);
        return response.IsSuccessStatusCode;
    }

    // Toggle Role
    public async Task<bool> ToggleRoleAsync(Guid partyId, PartyRole role, bool enable)
    {
        var response = await _http.PostAsync(
            $"api/parties/{partyId}/roles/{role}/toggle?enable={enable}", null);
        return response.IsSuccessStatusCode;
    }

    // Addresses
    public async Task<Guid?> AddAddressAsync(Guid partyId, PartyAddressResponseDto address)
    {
        var response = await _http.PostAsJsonAsync($"api/parties/{partyId}/addresses", address);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<Guid>();
    }

    public async Task<bool> UpdateAddressAsync(Guid partyId, Guid addressId, PartyAddressResponseDto address)
    {
        var response = await _http.PutAsJsonAsync($"api/parties/{partyId}/addresses/{addressId}", address);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> SetPrimaryAddressAsync(Guid partyId, Guid addressId)
    {
        var response = await _http.PostAsync($"api/parties/{partyId}/addresses/{addressId}/primary", null);
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> RemoveAddressAsync(Guid partyId, Guid addressId)
    {
        var response = await _http.DeleteAsync($"api/parties/{partyId}/addresses/{addressId}");
        return response.IsSuccessStatusCode;
    }

    public async Task<List<PartyAddressResponseDto>> GetAddressesAsync(Guid partyId)
    {

        var party = await _http.GetFromJsonAsync<PartyDetailResponseDto>($"api/parties/{partyId}");
        return party?.Addresses?.ToList() ?? new List<PartyAddressResponseDto>();
    }


    // Localizations
    public async Task<Guid?> UpsertLocalizationAsync(Guid partyId, PartyLocalizationResponseDto loc)
    {
        var response = await _http.PostAsJsonAsync($"api/parties/{partyId}/upsert-localizations", loc);
        if (!response.IsSuccessStatusCode) return null;
        return await response.Content.ReadFromJsonAsync<Guid>();
    }

    public async Task<bool> RemoveLocalizationAsync(Guid partyId, Guid locId)
    {
        var response = await _http.DeleteAsync($"api/parties/{partyId}/localizations/{locId}");
        return response.IsSuccessStatusCode;
    }

    public async Task<PartyLocalizationResponseDto?> GetLocalizationAsync(Guid partyId, string lang)
    {
        return await _http.GetFromJsonAsync<PartyLocalizationResponseDto>($"api/parties/{partyId}/localizations?lang={lang}");

    }



}
