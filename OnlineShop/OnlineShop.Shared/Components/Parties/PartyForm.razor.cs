using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Modules.Settings.Dto;

namespace OnlineShop.Shared.Components.Parties;

public partial class PartyForm
{
    [Inject] PartyService PartyService { get; set; } = default!;
    [Inject] SettingsService SettingsService { get; set; } = default!;
    [Inject] ISnackbar Snackbar { get; set; } = default!;

    [Parameter] public Guid? PartyId { get; set; }
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;


    private CreatePartyCommand model = new();
    private List<LanguageResponseDto> availableLanguages = new();
    private List<LanguageResponseDto> displayedLanguages = new();
    private string selectedLanguage = "en-US";
    private bool isLoading = true;

    private Dictionary<string, string> displayNameValues = new();
    private Dictionary<string, string> legalNameValues = new();
    private Dictionary<string, string> firstNameValues = new();
    private Dictionary<string, string> lastNameValues = new();

    protected override async Task OnInitializedAsync()
    {
        availableLanguages = (await SettingsService.GetLanguagesAsync()).Items
                             .Where(l => !l.IsArchived)
                             .ToList();

        if (!PartyId.HasValue)
        {
           
           //Create
            selectedLanguage = availableLanguages.FirstOrDefault(l => l.Id == "en-US")?.Id
                               ?? availableLanguages.FirstOrDefault()?.Id
                               ?? "en-US";
            var lang = availableLanguages.First(l => l.Id == selectedLanguage);
            displayedLanguages.Add(lang);

            displayNameValues[selectedLanguage] = "";
            legalNameValues[selectedLanguage] = "";
            firstNameValues[selectedLanguage] = "";
            lastNameValues[selectedLanguage] = "";

            model.Type = PartyType.Person;
        }
        else
        {
            //Edit
            var party = await PartyService.GetPartyDetailsAsync(PartyId.Value);
            if (party != null)
            {
                model.Type = party.Type;
                model.Roles = party.Roles;
                model.Email = party.Email;
                model.Phone = party.Phone;
                model.Mobile = party.Mobile;
                model.NationalId = party.NationalId;
                model.BirthDate = party.BirthDate;
                model.IsActive = party.IsActive;
                model.Addresses = party.Addresses?.Select(a => new AddAddressCommand
                {
                    Id = a.Id,
                    City = a.City,
                    AddressLine = a.AddressLine,
                    PostalCode = a.PostalCode,
                    CountryCode = a.CountryCode,
                    IsPrimary = a.IsPrimary
                }).ToList() ?? new();

                //Available localizations
                if (party.Localizations != null && party.Localizations.Any())
                {
                    foreach (var loc in party.Localizations)
                    {
                        var lang = availableLanguages.FirstOrDefault(l => l.Id == loc.LanguageCode);
                        if (lang != null)
                        {
                            displayedLanguages.Add(lang);
                            displayNameValues[lang.Id] = loc.DisplayName ?? "";
                            legalNameValues[lang.Id] = loc.LegalName ?? "";
                            firstNameValues[lang.Id] = loc.FirstName ?? "";
                            lastNameValues[lang.Id] = loc.LastName ?? "";
                        }
                    }
                    // Select the user's first language for editing
                    selectedLanguage = displayedLanguages.First().Id;
                }
            }
        }

        isLoading = false;
    }

    private Dictionary<string, string> GetLocalizationDict(string field) => field switch
    {
        "Display Name" => displayNameValues,
        "Legal Name" => legalNameValues,
        "First Name" => firstNameValues,
        "Last Name" => lastNameValues,
        _ => new Dictionary<string, string>()
    };

    private void OnLocalizationChanged(string field, Dictionary<string, string> value)
    {
        switch (field)
        {
            case "Display Name": displayNameValues = value; break;
            case "Legal Name": legalNameValues = value; break;
            case "First Name": firstNameValues = value; break;
            case "Last Name": lastNameValues = value; break;
        }
    }

    private void OnAddressesChanged(List<AddAddressCommand> addresses) => model.Addresses = addresses;

    private async Task OnRoleChanged(PartyRole role, bool isChecked)
    {
        if (isChecked)
            model.Roles |= role;
        else
            model.Roles &= ~role;

        StateHasChanged();
        await Task.CompletedTask;
    }

    private async Task SaveAsync()
    {
        //Preparing localizations
        var updatedLocalizations = new List<UpsertLocalizationCommand>
        {
            new()
            {
                LanguageCode = selectedLanguage,
                DisplayName = displayNameValues.GetValueOrDefault(selectedLanguage, ""),
                LegalName = legalNameValues.GetValueOrDefault(selectedLanguage, ""),
                FirstName = firstNameValues.GetValueOrDefault(selectedLanguage, ""),
                LastName = lastNameValues.GetValueOrDefault(selectedLanguage, "")
            }
        };

        // Keep other languages ​​as they were before
        if (model.Localizations != null)
        {
            foreach (var loc in model.Localizations)
            {
                if (loc.LanguageCode != selectedLanguage)
                    updatedLocalizations.Add(loc);
            }
        }

        model.Localizations = updatedLocalizations;

        if (PartyId.HasValue)
        {
            var updateModel = new UpdatePartyCommand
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
            };

            var success = await PartyService.UpdatePartyAsync(PartyId.Value, updateModel);
            if (success)
                MudDialog.Close(DialogResult.Ok(true));
            //else
            //    Snackbar.Add("Error updating party.", Severity.Error);
        }
        else
        {
            var newId = await PartyService.CreatePartyAsync(model);
            if (newId != null)
                MudDialog.Close(DialogResult.Ok(true));
        }
    }

    private void Cancel() => MudDialog.Cancel();
}
