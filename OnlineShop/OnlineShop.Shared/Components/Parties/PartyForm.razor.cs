using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Components.Parties;

public partial class PartyForm
{
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

    [Parameter] public Guid? PartyId { get; set; }
    [Parameter] public EventCallback<bool> FormClosed { get; set; }

    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private PartyService PartyService { get; set; } = default!;
    [Inject] private SettingsService SettingsService { get; set; } = default!;

    private CreatePartyCommand model = new();
    private List<LanguageOption> languages = new();
    private string selectedLanguage = "en-US";
    private PartyRole selectedRole = PartyRole.None;
    private record RoleOption(PartyRole Value, string Label);

    private Dictionary<string, string> displayNameDict = new();
    private Dictionary<string, string> legalNameDict = new();
    private Dictionary<string, string> firstNameDict = new();
    private Dictionary<string, string> lastNameDict = new();

    protected override async Task OnInitializedAsync()
    {
        var langs = await SettingsService.GetLanguagesAsync();
        languages = langs.Items.Select(l => new LanguageOption(l.Id, l.Name)).ToList();

        if (!languages.Any())
            languages.Add(new LanguageOption("en-US", "English"));

        selectedLanguage = languages.First().Code;

        // مقداردهی اولیه دیکشنری‌ها
        foreach (var lang in languages)
        {
            displayNameDict[lang.Code] = "";
            legalNameDict[lang.Code] = "";
            firstNameDict[lang.Code] = "";
            lastNameDict[lang.Code] = "";
        }

        if (PartyId.HasValue)
        {
            var party = await PartyService.GetPartyDetailsAsync(PartyId.Value);
            if (party != null)
            {
                model = new CreatePartyCommand
                {
                    Type = party.Type,
                    Email = party.Email,
                    Phone = party.Phone,
                    Mobile = party.Mobile,
                    NationalId = party.NationalId,
                    BirthDate = party.BirthDate,
                    IsActive = party.IsActive,
                    Roles = party.Roles,
                    Addresses = party.Addresses.Select(a => new AddAddressCommand
                    {
                        Id = a.Id,
                        City = a.City,
                        AddressLine = a.AddressLine,
                        PostalCode = a.PostalCode,
                        CountryCode = a.CountryCode,
                        IsPrimary = a.IsPrimary
                    }).ToList(),
                    Localizations = party.Localizations.Select(l => new UpsertLocalizationCommand
                    {
                        Id = l.Id,
                        LanguageCode = l.LanguageCode,
                        DisplayName = l.DisplayName,
                        LegalName = l.LegalName,
                        FirstName = l.FirstName,
                        LastName = l.LastName
                    }).ToList()
                };

                // مقداردهی دیکشنری‌های لوکالیزیشن
                foreach (var loc in model.Localizations)
                {
                    displayNameDict[loc.LanguageCode] = loc.DisplayName ?? "";
                    legalNameDict[loc.LanguageCode] = loc.LegalName ?? "";
                    firstNameDict[loc.LanguageCode] = loc.FirstName ?? "";
                    lastNameDict[loc.LanguageCode] = loc.LastName ?? "";
                }

                selectedRole = model.Roles;
            }
        }

        if (model.Addresses == null || !model.Addresses.Any())
            model.Addresses = new List<AddAddressCommand> { new() };
    }

    private void AddAddress() => model.Addresses.Add(new AddAddressCommand());
    private void RemoveAddress(int i) => model.Addresses.RemoveAt(i);

    private async Task OnRoleChanged(PartyRole role, bool isChecked)
    {
        if (isChecked)
        {
            model.Roles |= role;
        }
        else
        {
            model.Roles &= ~role;
        }

        StateHasChanged();
        await Task.CompletedTask;
    }

    private async Task SaveAsync()
    {
        model.Localizations = languages.Select(l => new UpsertLocalizationCommand
        {
            Id = Guid.NewGuid(),
            LanguageCode = l.Code,
            DisplayName = displayNameDict[l.Code],
            LegalName = legalNameDict[l.Code],
            FirstName = firstNameDict[l.Code],
            LastName = lastNameDict[l.Code]
        }).ToList();

        model.Roles = selectedRole;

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
            var id = await PartyService.CreatePartyAsync(model);
            success = id != null;
        }

        if (success)
            MudDialog.Close(DialogResult.Ok(true));
        else
            Snackbar.Add("Error saving party.", Severity.Error);
    }

    private void Cancel() => MudDialog.Cancel();
}
