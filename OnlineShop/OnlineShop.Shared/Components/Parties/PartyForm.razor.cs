using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Modules.Parties.ViewModels;
using OnlineShop.Shared.Services;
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

        private List<PartyAddressResponseDto> uiAddresses = new();
        private CreatePartyCommand model = new();
        private PartyFormViewModel vm = default!;
        private MudForm? formRef;

        //the list of languages ​​is extracted from the Localizations keys
        private List<LanguageOption> languageOptions = new();
        private IReadOnlyList<LanguageOption> LanguageOptions => languageOptions;
        private List<PartyLocalizationResponseDto> originalLocalizations = new();

        protected override async Task OnInitializedAsync()
        {
            vm = new PartyFormViewModel(LanguageCoordinator);
            vm.StateChanged += StateHasChanged;

            //get the list of languages
            var langs = await SettingsService.GetLanguagesAsync();
            languageOptions = langs.Items.Select(l => new LanguageOption(l.Id, l.Name)).ToList();

            //initialize vm for all languages
            await vm.InitializeAsync(languageOptions);

            if (!PartyId.HasValue)
            {
                model = new CreatePartyCommand
                {
                    Type = PartyType.Person,
                    IsActive = true,
                    Addresses = new(),
                    Localizations = vm.GetValues().ToList()  //initialize dictionaries
                };
            }

            else
            {
                await LoadForEditAsync();
            }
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

            uiAddresses = party.Addresses.ToList();
            model.Addresses = party.Addresses.Select(a => new AddAddressCommand
            {
                Id = a.Id,
                City = a.City,
                AddressLine = a.AddressLine,
                PostalCode = a.PostalCode,
                CountryCode = a.CountryCode,
                IsPrimary = a.IsPrimary
            }).ToList();

            originalLocalizations = party.Localizations.ToList();

            foreach (var loc in party.Localizations)
            {
                if (!string.IsNullOrEmpty(loc.LanguageCode)
                    && languageOptions.Any(l => l.Code == loc.LanguageCode))
                {
                    vm.SetDisplayName(loc.LanguageCode, loc.DisplayName ?? "");
                    vm.SetLegalName(loc.LanguageCode, loc.LegalName ?? "");
                    vm.SetFirstName(loc.LanguageCode, loc.FirstName ?? "");
                    vm.SetLastName(loc.LanguageCode, loc.LastName ?? "");
                }
            }

            //active language = user language (first available localization)
            var activeLang = party.Localizations
                .Select(l => l.LanguageCode)
                .FirstOrDefault(code => languageOptions.Any(l => l.Code == code))
                ?? languageOptions.First().Code;

            await LanguageCoordinator.SetLanguageAsync(activeLang);

            StateHasChanged();
        }

        private List<UpsertLocalizationCommand> MergeLocalizations()
        {
            var vmValues = vm.GetValues();
            var result = new List<UpsertLocalizationCommand>();

            foreach (var lang in languageOptions)
            {
                var fromVm = vmValues.FirstOrDefault(v => v.LanguageCode == lang.Code);
                var fromDb = originalLocalizations.FirstOrDefault(v => v.LanguageCode == lang.Code);

                //we have no data → don't send
                if (fromVm == null && fromDb == null)
                continue;

                var displayName =
                    !string.IsNullOrWhiteSpace(fromVm?.DisplayName)
                        ? fromVm!.DisplayName
                        : fromDb?.DisplayName;

                // DisplayName is required
                if (string.IsNullOrWhiteSpace(displayName))
                    throw new InvalidOperationException
                        ($"DisplayName is required for language '{lang.Code}'");
                /* continue;*/
                result.Add(new UpsertLocalizationCommand
                {
                    LanguageCode = lang.Code,
                    DisplayName = displayName,

                    LegalName = !string.IsNullOrWhiteSpace(fromVm?.LegalName)
                        ? fromVm!.LegalName
                        : fromDb?.LegalName,

                    FirstName = !string.IsNullOrWhiteSpace(fromVm?.FirstName)
                        ? fromVm!.FirstName
                        : fromDb?.FirstName,

                    LastName = !string.IsNullOrWhiteSpace(fromVm?.LastName)
                        ? fromVm!.LastName
                        : fromDb?.LastName
                });
            }

            return result;
        }

        private async Task SaveAsync()
        {
            if (PartyId.HasValue)
            {
                var mergedLocalizations = MergeLocalizations();

                var ok = await PartyService.UpdatePartyAsync(
                    PartyId.Value,
                    new UpdatePartyCommand
                    {
                        Roles = model.Roles,
                        Email = model.Email,
                        Phone = model.Phone,
                        Mobile = model.Mobile,
                        NationalId = model.NationalId,
                        BirthDate = model.BirthDate,
                        IsActive = model.IsActive,
                        Addresses = model.Addresses,
                        Localizations = mergedLocalizations
                    });

                if (ok)
                    MudDialog.Close(DialogResult.Ok(true));

                return;
            }

            // Create
            model.Localizations = vm.GetValues().ToList();

            var id = await PartyService.CreatePartyAsync(model);
            if (id != null)
                MudDialog.Close(DialogResult.Ok(true));
        }

        private void OnUiAddressesChanged(List<PartyAddressResponseDto> list)
        {
            uiAddresses = list;

            model.Addresses = list.Select(a => new AddAddressCommand
            {
                Id = a.Id,
                City = a.City,
                AddressLine = a.AddressLine,
                PostalCode = a.PostalCode,
                CountryCode = a.CountryCode,
                IsPrimary = a.IsPrimary
            }).ToList();
        }

        private async Task OnRoleChanged(PartyRole role, bool isChecked)
        {
            if (isChecked)
                model.Roles |= role;
            else
                model.Roles &= ~role;

            //only when party exists
            if (PartyId.HasValue)
            {
                await PartyService.ToggleRoleAsync(
                    PartyId.Value,
                    role,
                    isChecked
                );
            }
            StateHasChanged();
            await Task.CompletedTask;
        }

        public void Dispose()
        {
            vm.StateChanged -= StateHasChanged;
            vm.Dispose();
        }
    }
}
