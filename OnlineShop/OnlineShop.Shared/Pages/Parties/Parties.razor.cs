using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Components.Parties;
using OnlineShop.Shared.Components.Parties.Dialogs;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Pages.Parties
{
    public partial class Parties
    {
        [Inject] private PartyService PartyService { get; set; }
        [Inject] private ISnackbar Snackbar { get; set; }
        [Inject] private IDialogService DialogService { get; set; }

        private List<PartyListItemDto> parties = new();
        private PartyRole? selectedRole;
        private PartyType? selectedType;
        private string term = string.Empty;
        private bool? isActive;
        private string lang = "en-US";

        protected override async Task OnInitializedAsync()
        {
            await LoadPartiesAsync();
        }

        private async Task LoadPartiesAsync()
        {
            var result = await PartyService.SearchPartiesAsync(
                page: 1,
                pageSize: 10,
                term: string.IsNullOrWhiteSpace(term) ? null : term,
                type: selectedType,
                anyRole: selectedRole,
                isActive: isActive,
                lang: lang
            );

            parties = result.Items.ToList();
        }

        private void ResetFilters()
        {
            term = string.Empty;
            selectedRole = null;
            selectedType = null;
            isActive = null;
            lang = "en-US";
            _ = LoadPartiesAsync();
        }

        private async Task AddParty()
        {
            var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small };
            var dialog = await DialogService.ShowAsync<PartyForm>("Add Party", options);
            var result = await dialog.Result;
            if (!result.Canceled) await LoadPartiesAsync();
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
        }

        private async Task OpenFilterDialog()
        {
            var parameters = new DialogParameters
        {
            { "Term", term },
            { "SelectedType", selectedType },
            { "SelectedRole", selectedRole },
            { "IsActive", isActive },
            { "Lang", lang }
        };

            var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small };
            var dialog = await DialogService.ShowAsync<FilterDialog>("Filter Parties", parameters, options);
            var result = await dialog.Result;

            if (!result.Canceled)
            {
                var data = result.Data as Dictionary<string, object>;
                if (data != null)
                {
                    term = data.TryGetValue("Term", out var t) ? Convert.ToString(t) : string.Empty;

                    selectedType = data.TryGetValue("SelectedType", out var st) && st is PartyType pt ? (PartyType?)pt : null;

                    selectedRole = data.TryGetValue("SelectedRole", out var sr) && sr is PartyRole pr ? (PartyRole?)pr : null;

                    isActive = data.TryGetValue("IsActive", out var ia) && ia is bool b ? (bool?)b : null;

                    lang = data.TryGetValue("Lang", out var l) ? Convert.ToString(l) ?? "en-US" : "en-US";

                }

                await LoadPartiesAsync();
            }

        }
    }
}