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
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;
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

protected override async Task OnInitializedAsync()
{
    // --- Load languages ---
    var langList = await SettingsService.GetLanguagesAsync();

    languages = langList.Items
        .Select(l => new LanguageOption(l.Id, l.Name))
        .ToList();

    defaultLanguage = languages.FirstOrDefault()?.Code ?? "en-US";

    // --- Load Party for Edit ---
    if (PartyId.HasValue)
    {
        var party = await PartyService.GetPartyDetailsAsync(PartyId.Value);
        if (party != null)
        {
            model = new CreatePartyCommand
            {
                Type = party.Type,
                Roles = party.Roles,
                Email = party.Email,
                Phone = party.Phone,
                Mobile = party.Mobile,
                NationalId = party.NationalId,
                BirthDate = party.BirthDate,
                IsActive = party.IsActive,

                Addresses = party.Addresses?
                    .Select(a => new AddAddressCommand
                    {
                        Id = a.Id,
                        City = a.City,
                        AddressLine = a.AddressLine,
                        PostalCode = a.PostalCode,
                        CountryCode = a.CountryCode,
                        IsPrimary = a.IsPrimary
                    }).ToList()
                    ?? new List<AddAddressCommand>(),

                Localizations = party.Localizations?
                    .Select(l => new UpsertLocalizationCommand
                    {
                        Id = l.Id,
                        LanguageCode = l.LanguageCode,
                        DisplayName = l.DisplayName,
                        LegalName = l.LegalName,
                        FirstName = l.FirstName,
                        LastName = l.LastName
                    }).ToList()
                    ?? new List<UpsertLocalizationCommand>()
            };

            // Fill Dictionaries
            foreach (var loc in model.Localizations)
            {
                displayNameDict[loc.LanguageCode] = loc.DisplayName;
                legalNameDict[loc.LanguageCode] = loc.LegalName;
                firstNameDict[loc.LanguageCode] = loc.FirstName;
                lastNameDict[loc.LanguageCode] = loc.LastName;
            }
        }
    }
}

    private async Task OnAddressesChanged(List<AddAddressCommand> addresses)
    {
        model.Addresses = addresses;
    }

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
        model.Localizations = displayNameDict.Select(kvp => new UpsertLocalizationCommand
        {
            Id = Guid.NewGuid(),
            LanguageCode = kvp.Key,
            DisplayName = kvp.Value,
            LegalName = legalNameDict.ContainsKey(kvp.Key) ? legalNameDict[kvp.Key] : string.Empty,
            FirstName = firstNameDict.ContainsKey(kvp.Key) ? firstNameDict[kvp.Key] : string.Empty,
            LastName = lastNameDict.ContainsKey(kvp.Key) ? lastNameDict[kvp.Key] : string.Empty
        }).ToList();

        if (PartyId.HasValue)
        {
            var success = await PartyService.UpdatePartyAsync(PartyId.Value, new UpdatePartyCommand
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

            if (success)
                MudDialog.Close(DialogResult.Ok(true));
            else
                Snackbar.Add("Error updating party.", Severity.Error);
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
