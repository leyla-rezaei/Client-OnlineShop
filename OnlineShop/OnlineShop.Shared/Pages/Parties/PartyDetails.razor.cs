using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Pages.Parties
{
    public partial class PartyDetails
    {
        [Inject] private ISnackbar Snackbar { get; set; } = default!;
        [Inject] private PartyService PartyService { get; set; } = default!;

        public Guid PartyId { get; set; }
        private PartyDetailResponseDto? Party;
        private bool IsActive => Party?.IsActive ?? false;
        private string DisplayName =>
            Party?.Localizations?.FirstOrDefault(l => l.LanguageCode == "en-US")?.DisplayName
            ?? Party?.Localizations?.FirstOrDefault()?.DisplayName
            ?? "(Unnamed)";

        protected override async Task OnInitializedAsync()
        {
            await LoadPartyAsync();
        }

        private async Task LoadPartyAsync()
        {
            try
            {
                Party = await PartyService.GetPartyDetailsAsync(PartyId);

                // Ensure collections are not null
                Party.Localizations ??= new List<PartyLocalizationResponseDto>();
                Party.Addresses ??= new List<PartyAddressResponseDto>();
            }
            catch (Exception ex)
            {
                Snackbar.Add($"Failed to load party details: {ex.Message}", Severity.Error);
            }
        }
    }

}
