using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Modules.Parties.ViewModels;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Components.Parties
{
    public partial class PartyForm : ComponentBase, IDisposable
    {
        [Inject] private PartyService PartyService { get; set; } = default!;
        [Inject] private SettingsService SettingsService { get; set; } = default!;
        [Inject] private LanguageSelectionCoordinator LanguageCoordinator { get; set; } = default!;
        [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

        [Parameter] public Guid? PartyId { get; set; }

        private CreatePartyCommand model = new();
        private PartyFormViewModel vm;
        private bool isLoading = true;
        private MudForm? formRef;

        private IReadOnlyList<LanguageOption> LanguageOptions =>
            vm.AvailableLanguages.Select(l => new LanguageOption(l.Id, l.Name)).ToList();

        protected override async Task OnInitializedAsync()
        {
            vm = new PartyFormViewModel(LanguageCoordinator);
            vm.StateChanged += StateHasChanged;

            var langs = await SettingsService.GetLanguagesAsync();
            await vm.InitializeAsync(langs.Items);

            if (!PartyId.HasValue)
            {
                model = new CreatePartyCommand
                {
                    Type = PartyType.Person,
                    IsActive = true,
                    Addresses = new(),
                    Localizations = new()
                };
            }
            else
            {
                await LoadForEditAsync();
            }

            isLoading = false;
        }

        private async Task LoadForEditAsync()
        {
            var party = await PartyService.GetPartyDetailsAsync(PartyId.Value);
            if (party == null) return;

            model.Type = party.Type;
            model.Roles = party.Roles;
            model.Email = party.Email;
            model.Phone = party.Phone;
            model.Mobile = party.Mobile;
            model.NationalId = party.NationalId;
            model.BirthDate = party.BirthDate;
            model.IsActive = party.IsActive;
            model.Addresses = party.Addresses.Select(a => new AddAddressCommand
            {
                Id = a.Id,
                City = a.City,
                AddressLine = a.AddressLine,
                PostalCode = a.PostalCode,
                CountryCode = a.CountryCode,
                IsPrimary = a.IsPrimary
            }).ToList();

            foreach (var loc in party.Localizations)
            {
                vm.SetDisplayName(loc.LanguageCode, loc.DisplayName);
                vm.SetLegalName(loc.LanguageCode, loc.LegalName);
                vm.SetFirstName(loc.LanguageCode, loc.FirstName);
                vm.SetLastName(loc.LanguageCode, loc.LastName);

            }
        }

        private async Task SaveAsync()
        {
            model.Localizations = vm.GetValues().ToList();

            if (PartyId.HasValue)
            {
                var ok = await PartyService.UpdatePartyAsync(PartyId.Value, new UpdatePartyCommand
                {
                    Roles = model.Roles,
                    Email = model.Email,
                    Phone = model.Phone,
                    Mobile = model.Mobile,
                    NationalId = model.NationalId,
                    BirthDate = model.BirthDate,
                    IsActive = model.IsActive,
                    Localizations = model.Localizations,
                    Addresses = model.Addresses
                });

                if (ok) MudDialog.Close(DialogResult.Ok(true));
                return;
            }

            var id = await PartyService.CreatePartyAsync(model);
            if (id != null)
                MudDialog.Close(DialogResult.Ok(true));
        }

        private void OnAddressesChanged(List<AddAddressCommand> list)
            => model.Addresses = list;

        private Task OnRoleChanged(PartyRole role, bool v)
        {
            if (v) model.Roles |= role;
            else model.Roles &= ~role;
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            vm.StateChanged -= StateHasChanged;
            vm.Dispose();
        }
    }
}
