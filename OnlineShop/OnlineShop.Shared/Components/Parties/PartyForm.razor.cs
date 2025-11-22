using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Components.Parties;

public partial class PartyForm
{
    [Parameter] public Guid? PartyId { get; set; }
    [Parameter] public EventCallback<bool> FormClosed { get; set; }

    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private PartyService PartyService { get; set; } = default!;
    [Inject] private SettingsService SettingsService { get; set; } = default!;

    private CreatePartyCommand model = new();
    private List<LanguageOption> languages = new();
    private string defaultLanguage = "en-US";

    private Dictionary<string, string> displayNameDict = new();
    private Dictionary<string, string> legalNameDict = new();
    private Dictionary<string, string> firstNameDict = new();
    private Dictionary<string, string> lastNameDict = new();

    private string selectedLanguage;

    protected override async Task OnInitializedAsync()
    {
        var langList = await SettingsService.GetLanguagesAsync();
        languages = langList.Items.Select(l => new LanguageOption(l.Id, l.Name)).ToList();
        selectedLanguage = languages.FirstOrDefault()?.Code ?? "en-US";
        defaultLanguage = selectedLanguage;

        if (!PartyId.HasValue) model.Type = Enum.GetValues<PartyType>().Cast<PartyType>().First();

        if (PartyId.HasValue)
        {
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

                model.Localizations = party.Localizations?.Select(l => new UpsertLocalizationCommand
                {
                    Id = l.Id,
                    LanguageCode = l.LanguageCode,
                    DisplayName = l.DisplayName,
                    LegalName = l.LegalName,
                    FirstName = l.FirstName,
                    LastName = l.LastName
                }).ToList() ?? new List<UpsertLocalizationCommand>();

                foreach (var loc in model.Localizations)
                {
                    if (string.IsNullOrWhiteSpace(loc.LanguageCode)) continue;
                    displayNameDict[loc.LanguageCode] = loc.DisplayName ?? string.Empty;
                    legalNameDict[loc.LanguageCode] = loc.LegalName ?? string.Empty;
                    firstNameDict[loc.LanguageCode] = loc.FirstName ?? string.Empty;
                    lastNameDict[loc.LanguageCode] = loc.LastName ?? string.Empty;
                }
            }
        }

        if (!model.Addresses.Any()) model.Addresses.Add(new AddAddressCommand());

        // Initialize empty entries for all languages if not exist
        foreach (var lang in languages)
        {
            if (!displayNameDict.ContainsKey(lang.Code)) displayNameDict[lang.Code] = string.Empty;
            if (!legalNameDict.ContainsKey(lang.Code)) legalNameDict[lang.Code] = string.Empty;
            if (!firstNameDict.ContainsKey(lang.Code)) firstNameDict[lang.Code] = string.Empty;
            if (!lastNameDict.ContainsKey(lang.Code)) lastNameDict[lang.Code] = string.Empty;
        }
    }

    private void AddAddress() => model.Addresses.Add(new AddAddressCommand());
    private void RemoveAddress(int index) { if (index >= 0 && index < model.Addresses.Count) model.Addresses.RemoveAt(index); }

    private async Task OnRoleChanged(PartyRole role, bool isChecked)
    {
        if (isChecked) model.Roles |= role;
        else model.Roles &= ~role;
        StateHasChanged();
        await Task.CompletedTask;
    }

    private async Task SaveAsync()
    {
        model.Localizations = displayNameDict.Select(kvp => new UpsertLocalizationCommand
        {
            Id = Guid.NewGuid(),
            LanguageCode = kvp.Key,
            DisplayName = kvp.Value,
            LegalName = legalNameDict.ContainsKey(kvp.Key) ? legalNameDict[kvp.Key] : string.Empty,
            FirstName = firstNameDict.ContainsKey(kvp.Key) ? firstNameDict[kvp.Key] : string.Empty,
            LastName = lastNameDict.ContainsKey(kvp.Key) ? lastNameDict[kvp.Key] : string.Empty
        }).ToList();

        bool success;

        if (PartyId.HasValue)
        {
            success = await PartyService.UpdatePartyAsync(PartyId.Value, new UpdatePartyCommand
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
        }
        else
        {
            var newId = await PartyService.CreatePartyAsync(model);
            success = newId != null;
        }

        if (success)
        {
            Snackbar.Add("Party saved successfully.", Severity.Success);
            await FormClosed.InvokeAsync(true); 
        }
        else
        {
            Snackbar.Add("Error saving party.", Severity.Error);
        }
    }

    private void Cancel()
    {
        FormClosed.InvokeAsync(false);
    }
}
