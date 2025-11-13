using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Components.Parties;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Pages.Parties
{
    public partial class Parties
    {
        [Inject] private PartyService PartyService { get; set; }
        [Inject] private ISnackbar Snackbar { get; set; }
        [Inject] private IDialogService DialogService { get; set; }

        private List<PartyListItemDto> parties = new();

        protected override async Task OnInitializedAsync()
        {
            await LoadPartiesAsync();
        }

        private async Task LoadPartiesAsync()
        {
            try
            {
                var result = await PartyService.SearchPartiesAsync(); // lang پیش‌فرض en-US
                parties = result.Items.ToList();
            }
            catch (Exception ex)
            {
                Snackbar.Add($"Failed to load parties: {ex.Message}", Severity.Error);
            }
        }

        private async Task AddParty()
        {
            var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small };
            var dialog = await DialogService.ShowAsync<PartyForm>("Add Party", options);
            var result = await dialog.Result;
            if (!result.Canceled)
                await LoadPartiesAsync();
        }

        private async Task EditParty(Guid id)
        {
            var parameters = new DialogParameters { { "PartyId", id } };
            var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small };
            var dialog = await DialogService.ShowAsync<PartyForm>("Edit Party", parameters, options);
            var result = await dialog.Result;
            if (!result.Canceled)
                await LoadPartiesAsync();
        }

        private async Task ArchiveParty(Guid id)
        {
            bool? confirm = await DialogService.ShowMessageBox(
                "Confirm Archive",
                "Are you sure you want to archive this party?",
                yesText: "Archive",
                cancelText: "Cancel"
            );

            if (confirm != true) return;

            var success = await PartyService.ArchivePartyAsync(id);
            if (success)
            {
                Snackbar.Add("Party archived successfully", Severity.Success);
                await LoadPartiesAsync();
            }
            else
            {
                Snackbar.Add("Failed to archive party", Severity.Error);
            }
        }
    }

}
