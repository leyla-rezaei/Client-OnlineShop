using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Components.Parties;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Pages.Parties
{
    public partial class Parties
    {
        [Inject] private PartyService PartyService { get; set; } = default!;
        [Inject] private IDialogService DialogService { get; set; } = default!;
        [Inject] private IFilterService FilterService { get; set; } = default!;

        private List<PartyListItemDto> parties = new();

        // فیلترها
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
                pageSize: 1000,
                term: string.IsNullOrWhiteSpace(term) ? null : term,
                type: selectedType,
                anyRole: selectedRole,
                isActive: isActive,
                lang: lang
            );

            parties = result.Items.ToList();
        }

        private async Task AddParty()
        {
            var dialog = await DialogService.ShowAsync<PartyForm>(
                "Add Party",
                new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small }
            );

            if (!(await dialog.Result).Canceled)
                await LoadPartiesAsync();
        }

        private async Task EditParty(Guid id)
        {
            var parameters = new DialogParameters { { "PartyId", id } };
            var dialog = await DialogService.ShowAsync<PartyForm>(
                "Edit Party", parameters,
                new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small }
            );

            if (!(await dialog.Result).Canceled)
                await LoadPartiesAsync();
        }

        private async Task ArchiveParty(Guid id)
        {
            bool? confirm = await DialogService.ShowMessageBox(
                "Confirm delete",
                "Are you sure you want to delete this party?",
                yesText: "Delete",
                cancelText: "Cancel"
            );

            if (confirm != true) return;

            var success = await PartyService.ArchivePartyAsync(id);
            if (success)
                await LoadPartiesAsync();
        }

        private async Task OpenFilterDialog()
        {
            var result = await FilterService.OpenFilterDialogAsync<SearchPartiesRequestDto, SearchPartiesRequestDto>(
                title: "Filter Parties"
            );
            if (result != null)
            {
                term = result.Term ?? string.Empty;
                selectedType = result.Type;
                selectedRole = result.Role;
                isActive = result.IsActive;
                lang = result.lang ?? "en-US";

                await LoadPartiesAsync();
            }
        }

        private async Task ClearAllFilters()
        {
            term = string.Empty;
            selectedType = null;
            selectedRole = null;
            isActive = null;
            lang = "en-US";

            await LoadPartiesAsync();
        }

        private class SearchPartiesRequestDto
        {
            public string? Term { get; set; }
            public PartyType? Type { get; set; }
            public PartyRole? Role { get; set; }

            public bool? IsActive { get; set; }

            [FilterLookup(typeof(LanguageLookupProvider))]
            public string lang { get; set; } = "en-US";
        }
    }

}
