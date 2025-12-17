using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Services.Common;
using System.Net.Http.Json;

namespace OnlineShop.Shared.Services;

public class PartyService
{
    private readonly HttpClientHelper _helper;

    public PartyService(HttpClientHelper helper)
    {
        _helper = helper;
    }


    //Search
    public async Task<PagedResult<PartyListItemDto>> SearchPartiesAsync(
        int page = 1, int pageSize = 20, string? term = null,
        PartyType? type = null, PartyRole? anyRole = null,
        bool? isActive = null, string lang = "en-US", CancellationToken ct = default)
    {
        var query = new Dictionary<string, string>
        {
            ["page"] = page.ToString(),
            ["pageSize"] = pageSize.ToString(),
            ["lang"] = lang
        };

        if (!string.IsNullOrWhiteSpace(term)) query["term"] = term;
        if (type.HasValue) query["type"] = type.Value.ToString();
        if (anyRole.HasValue) query["anyRole"] = anyRole.Value.ToString();
        if (isActive.HasValue) query["isActive"] = isActive.Value.ToString();

        return await _helper.GetList<PartyListItemDto>("parties/search", page, pageSize, query, ct);
    }

    //Details
    public async Task<PartyDetailResponseDto?> GetPartyDetailsAsync(Guid partyId, CancellationToken ct = default)
    {
        return await _helper.GetSingle<PartyDetailResponseDto>($"parties/{partyId}", null, ct);
    }

    //Create
    public async Task<Guid?> CreatePartyAsync(CreatePartyCommand command, CancellationToken ct = default)
    {
        return await _helper.Post<Guid>("parties", command, ct);
    }

    //Update
    public async Task<bool> UpdatePartyAsync(Guid partyId, UpdatePartyCommand command, CancellationToken ct = default)
    {
        command.PartyId = partyId;
        return await _helper.Put($"parties/{partyId}", command, ct);
    }

    public async Task<bool> SetPartyActiveStatusAsync(Guid partyId, bool isActive, CancellationToken ct = default)
    {
        var update = new UpdatePartyCommand
        {
            IsActive = isActive
        };
        return await UpdatePartyAsync(partyId, update, ct);
    }

    //Archive
    public async Task<bool> ArchivePartyAsync(Guid partyId, CancellationToken ct = default)
    {
        return await _helper.Post($"parties/{partyId}/archive", null, ct);
    }

    //Toggle Role
    public async Task<bool> ToggleRoleAsync(Guid partyId, PartyRole role, bool enable, CancellationToken ct = default)
    {
        var url = $"api/parties/{partyId}/roles/{role}/toggle?enable={enable}";
        return await _helper.Post(url, null, ct);
    }

    //Add new address
    public async Task<Guid?> AddAddressAsync(Guid partyId, AddAddressCommand command, CancellationToken ct = default)
    {
        command.PartyId = partyId;
        return await _helper.Post<Guid>($"parties/{partyId}/addresses", command, ct);
    }

    //Update existing address
    public async Task<bool> UpdateAddressAsync(Guid partyId, Guid addressId, UpdateAddressCommand command, CancellationToken ct = default)
    {
        command.PartyId = partyId;
        command.AddressId = addressId;
        return await _helper.Put($"parties/{partyId}/addresses/{addressId}", command, ct);
    }

    //Set address as primary
    public async Task<bool> SetPrimaryAddressAsync(Guid partyId, Guid addressId, CancellationToken ct = default)
    {
        return await _helper.Post($"parties/{partyId}/addresses/{addressId}/primary", null, ct);
    }

    //Remove address
    public async Task<bool> RemoveAddressAsync(Guid partyId, Guid addressId, CancellationToken ct = default)
    {
        return await _helper.Delete($"parties/{partyId}/addresses/{addressId}", ct);
    }

    //Get list of addresses (wrapper around GetPartyDetailsAsync)
    public async Task<List<PartyAddressResponseDto>> GetAddressesAsync(Guid partyId, CancellationToken ct = default)
    {
        var details = await GetPartyDetailsAsync(partyId, ct);
        return details?.Addresses?.ToList() ?? new List<PartyAddressResponseDto>();
    }

    //Upsert (insert or update)

    public async Task<Guid?> UpsertLocalizationAsync(Guid partyId, UpsertLocalizationCommand command, CancellationToken ct = default)
    {
        var newCommand = command with
        {
            PartyId = partyId
        };

        return await _helper.Post<Guid>($"parties/{partyId}/upsert-localizations", newCommand, ct);
    }

    //Delete localization
    public async Task<bool> RemoveLocalizationAsync(Guid partyId, Guid localizationId, CancellationToken ct = default)
    {
        return await _helper.Delete($"parties/{partyId}/localizations/{localizationId}", ct);
    }

    //Get localization
    public async Task<PartyLocalizationResponseDto?> GetLocalizationAsync(Guid partyId, string lang, CancellationToken ct = default)
    {
        var query = new Dictionary<string, string> { ["lang"] = lang };
        return await _helper.GetSingle<PartyLocalizationResponseDto>($" parties/{partyId}/localizations", query, ct);
    }
}
