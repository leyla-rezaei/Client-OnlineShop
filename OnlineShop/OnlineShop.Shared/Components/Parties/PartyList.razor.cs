using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;

namespace OnlineShop.Shared.Components.Parties;

public partial class PartyList
{
    private List<PartyListItemDto> parties = new();
    private string? searchTerm;
    private PartyType? filterType;
    private PartyRole? filterRole;
    private bool filterActive = false;
    private IEnumerable<string> languages = new List<string>();
    private string selectedLang = "en-US";

    protected override async Task OnInitializedAsync()
    {
        await LoadLanguagesAsync();
        await LoadPartiesAsync();
    }

    private async Task LoadLanguagesAsync()
    {
        var langs = (await SettingsService.GetLanguagesAsync()).Items;
        languages = langs.Select(l => l.Id).ToList();
        selectedLang = languages.FirstOrDefault() ?? "en-US";
    }

    private async Task LoadPartiesAsync()
    {
        try
        {
            var result = await PartyService.SearchPartiesAsync(
                page: 1,
                pageSize: 50,
                term: searchTerm,
                type: filterType,
                anyRole: filterRole,
                isActive: filterActive,
                lang: selectedLang
            );
            parties = result.Items.ToList();
        }
        catch (Exception ex)
        {
            Snackbar.Add($"Failed to load parties: {ex.Message}", Severity.Error);
        }
    }

    private async Task AddParty()
    {
        var parameters = new DialogParameters();
        var dialog =await DialogService.ShowAsync<PartyForm>("Add Party", parameters);
        var result = await dialog.Result;
        if (!result.Canceled) await LoadPartiesAsync();
    }

    private async Task EditParty(Guid partyId)
    {
        var parameters = new DialogParameters { { "PartyId", partyId } };
        var dialog =await DialogService.ShowAsync<PartyForm>("Edit Party", parameters);
        var result = await dialog.Result;
        if (!result.Canceled) await LoadPartiesAsync();
    }

    private async Task DeleteParty(Guid partyId)
    {
        bool? confirm = await DialogService.ShowMessageBox("Delete Party",
            "Are you sure you want to archive this party?",
            yesText: "Yes", cancelText: "No");

        if (confirm == true)
        {
            var success = await PartyService.ArchivePartyAsync(partyId);
            if (success)
            {
                Snackbar.Add("Party archived successfully.", Severity.Success);
                await LoadPartiesAsync();
            }
            else
            {
                Snackbar.Add("Error archiving party.", Severity.Error);
            }
        }
    }
}
