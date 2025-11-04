using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Components.Parties;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Pages.Parties;

public partial class Parties
{
    [Inject] public PartyService PartyService { get; set; }
    [Inject] public ISnackbar Snackbar { get; set; }
    [Inject] public IDialogService _dialogService { get; set; }
    [Inject] public HttpClientHelper _helperMethodes { get; set; }


    private MudTable<PartyListItemDto>? table;

    // Load parties using PartyService
    private async Task<TableData<PartyListItemDto>> LoadParties(TableState state, CancellationToken cancellationToken)
    {
        try
        {
            int page = state.Page + 1;
            int pageSize = state.PageSize;

            var result = await PartyService.SearchPartiesAsync(page: page, pageSize: pageSize, lang: "en-US");

            return new TableData<PartyListItemDto>
            {
                Items = result.Items.ToList(),
                TotalItems = result.Total
            };
        }
        catch (Exception ex)
        {
            Snackbar.Add($"Failed to load parties: {ex.Message}", Severity.Error);
            return new TableData<PartyListItemDto>
            {
                Items = new List<PartyListItemDto>(),
                TotalItems = 0
            };
        }
    }

    private async Task ReloadTableAsync()
    {
        if (table is not null)
            await table.ReloadServerData();
    }

    private async Task AddParty()
    {
        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small };
        var dialog = await _dialogService.ShowAsync<PartyForm>("Add Party", options);
        var result = await dialog.Result;

        if (!result.Canceled)
            await ReloadTableAsync();
    }

    private async Task EditParty(Guid id)
    {
        var parameters = new DialogParameters { { "PartyId", id } };
        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small };
        var dialog = await _dialogService.ShowAsync<PartyForm>("Edit Party", parameters, options);
        var result = await dialog.Result;

        if (!result.Canceled)
            await ReloadTableAsync();
    }

    private async Task ArchiveParty(Guid id)
    {
        bool? confirm = await _dialogService.ShowMessageBox(
            "Confirm Archive",
            "Are you sure you want to archive this party?",
            yesText: "Archive",
            cancelText: "Cancel"
        );

        if (confirm != true)
            return;

        var success = await PartyService.ArchivePartyAsync(id);
        if (success)
        {
            Snackbar.Add("Party archived successfully", Severity.Success);
            await ReloadTableAsync();
        }
        else
        {
            Snackbar.Add("Failed to archive party", Severity.Error);
        }
    }

}
