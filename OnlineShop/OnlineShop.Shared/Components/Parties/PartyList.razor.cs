using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Modules.Settings.Dto;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Components.Parties;

public partial class PartyList
{
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private PartyService PartyService { get; set; } = default!;
    [Inject] private SettingsService SettingsService { get; set; } = default!;

    private List<PartyListItemDto> parties = new();
    private string? searchTerm;
    private PartyType? filterType;
    private PartyRole? filterRole;
    private bool filterActive = false;

    //for multilingual text field
    private List<LanguageOption> languageOptions = new();
    private string selectedLang = "en-US";

   // private IEnumerable<string> languages = new List<string>();

    private List<LanguageResponseDto> languagesFull = new();

    protected override async Task OnInitializedAsync()
    {
        await LoadLanguagesAsync();
        await LoadPartiesAsync();
    }

    private async Task LoadLanguagesAsync()
    {
        languagesFull = (await SettingsService.GetLanguagesAsync()).Items.ToList();
        languageOptions = languagesFull.Select(l => new LanguageOption(l.Id, l.Name)).ToList();

        selectedLang = languageOptions.FirstOrDefault()?.Code ?? "en-US";
    }

    private async Task LoadPartiesAsync()
    {
        var result = await PartyService.SearchPartiesAsync(
            page: 1,
            pageSize: 50,
            term: searchTerm,
            type: filterType,
            anyRole: filterRole,
            isActive: filterActive,
            lang: selectedLang //compatible with multilingual text field
        );

        parties = result.Items.ToList();
    }

    private async Task AddParty()
    {
        var dialog = await DialogService.ShowAsync<PartyForm>("Add Party");
        var result = await dialog.Result;

        if (!result.Canceled)
            await LoadPartiesAsync();
    }

    private async Task EditParty(Guid partyId)
    {
        var dialog = await DialogService.ShowAsync<PartyForm>("Edit Party",
            new DialogParameters { { "PartyId", partyId } });

        var result = await dialog.Result;

        if (!result.Canceled)
            await LoadPartiesAsync();
    }

    private async Task TogglePartyStatus(PartyListItemDto party, bool isActive)
    {
        var ok = await PartyService.SetPartyActiveStatusAsync(party.Id, isActive);

        if (ok)
        {
            party.IsActive = isActive;
            StateHasChanged();
        }
    }
}
