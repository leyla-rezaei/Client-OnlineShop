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

    [Parameter] public Guid? PartyId { get; set; }
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

    private CreatePartyCommand model = new();
    private List<LanguageResponseDto> availableLanguages = new();
    private string selectedLanguage = "en-US";

    // Dictionaries for MultilingualTextField
    private Dictionary<string, string> displayNameValues = new();
    private Dictionary<string, string> legalNameValues = new();
    private Dictionary<string, string> firstNameValues = new();
    private Dictionary<string, string> lastNameValues = new();

    // All localizations
    private Dictionary<string, UpsertLocalizationCommand> allLocalizations = new();

    private bool isLoading = true;

    protected override async Task OnInitializedAsync()
    {
        var langsResult = await SettingsService.GetLanguagesAsync();
        availableLanguages = langsResult.Items?.Where(l => !l.IsArchived).ToList() ?? new List<LanguageResponseDto>();

        if (!availableLanguages.Any())
        {
            isLoading = false;
            return;
        }

        if (!PartyId.HasValue)
        {
            // CREATE
            var def = availableLanguages.FirstOrDefault(l => l.Id == "en-US") ?? availableLanguages.First();
            selectedLanguage = def.Id;

            displayedLanguageInit(def.Id);

            model = new CreatePartyCommand
            {
                Type = PartyType.Person,
                IsActive = true,
                Addresses = new List<AddAddressCommand>(),
                Localizations = new List<UpsertLocalizationCommand>()
            };
        }
        else
        {
            // EDIT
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
                }).ToList() ?? new List<AddAddressCommand>();

                if (party.Localizations != null)
                {
                    foreach (var loc in party.Localizations)
                    {
                        allLocalizations[loc.LanguageCode] = new UpsertLocalizationCommand
                        {
                            Id = loc.Id,
                            LanguageCode = loc.LanguageCode,
                            DisplayName = loc.DisplayName ?? "",
                            LegalName = loc.LegalName ?? "",
                            FirstName = loc.FirstName ?? "",
                            LastName = loc.LastName ?? ""
                        };
                    }

                    var firstLang = party.Localizations.FirstOrDefault()?.LanguageCode ?? "en-US";
                    selectedLanguage = availableLanguages.Any(l => l.Id == firstLang) ? firstLang : availableLanguages.First().Id;
                }
                else
                {
                    selectedLanguage = availableLanguages.FirstOrDefault(l => l.Id == "en-US")?.Id ?? availableLanguages.First().Id;
                }

                displayedLanguageInit(selectedLanguage);
            }
        }

        isLoading = false;
    }

    private void displayedLanguageInit(string langCode)
    {
        if (!allLocalizations.ContainsKey(langCode))
        {
            allLocalizations[langCode] = new UpsertLocalizationCommand { LanguageCode = langCode };
        }

        var loc = allLocalizations[langCode];
        displayNameValues[langCode] = loc.DisplayName;
        legalNameValues[langCode] = loc.LegalName;
        firstNameValues[langCode] = loc.FirstName;
        lastNameValues[langCode] = loc.LastName;
    }
    private Task OnLanguageChanged(string newLang)
    {
        selectedLanguage = newLang;
        displayedLanguageInit(newLang);
        StateHasChanged();
        return Task.CompletedTask;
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
            case "Display Name": displayNameValues = value ?? new Dictionary<string, string>(); break;
            case "Legal Name": legalNameValues = value ?? new Dictionary<string, string>(); break;
            case "First Name": firstNameValues = value ?? new Dictionary<string, string>(); break;
            case "Last Name": lastNameValues = value ?? new Dictionary<string, string>(); break;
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

    private void UpdateSelectedLanguageValues()
    {
        allLocalizations[selectedLanguage] = new UpsertLocalizationCommand
        {
            LanguageCode = selectedLanguage,
            DisplayName = displayNameValues.GetValueOrDefault(selectedLanguage, ""),
            LegalName = legalNameValues.GetValueOrDefault(selectedLanguage, ""),
            FirstName = firstNameValues.GetValueOrDefault(selectedLanguage, ""),
            LastName = lastNameValues.GetValueOrDefault(selectedLanguage, "")
        };
    }

    private async Task SaveAsync()
    {
        UpdateSelectedLanguageValues();
        model.Localizations = allLocalizations.Values.ToList();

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

            var ok = await PartyService.UpdatePartyAsync(PartyId.Value, updateModel);
            if (ok) MudDialog.Close(DialogResult.Ok(true));
        }
        else
        {
            var newId = await PartyService.CreatePartyAsync(model);
            if (newId != null) MudDialog.Close(DialogResult.Ok(true));
        }
    }

    private void Cancel() => MudDialog.Cancel();
}
