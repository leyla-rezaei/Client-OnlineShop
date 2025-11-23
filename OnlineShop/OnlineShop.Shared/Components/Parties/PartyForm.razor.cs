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

    private CreatePartyCommand model = new CreatePartyCommand
    {
        Type = PartyType.Person,
        Addresses = new List<AddAddressCommand> { new() }
    };

    private List<LanguageOption> languages = new();
    private string selectedLanguage = "en-US";
    private PartyRole selectedRole = PartyRole.None;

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

        // init dictionaries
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
                model.Type = party.Type;
                model.Email = party.Email;
                model.Phone = party.Phone;
                model.Mobile = party.Mobile;
                model.NationalId = party.NationalId;
                model.BirthDate = party.BirthDate;
                model.IsActive = party.IsActive;
                model.Roles = party.Roles;

                model.Addresses = party.Addresses?.Any() == true
                    ? party.Addresses.Select(a => new AddAddressCommand
                    {
                        Id = a.Id,
                        City = a.City,
                        AddressLine = a.AddressLine,
                        PostalCode = a.PostalCode,
                        CountryCode = a.CountryCode,
                        IsPrimary = a.IsPrimary
                    }).ToList()
                    : new List<AddAddressCommand> { new() };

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
                    displayNameDict[loc.LanguageCode] = loc.DisplayName ?? "";
                    legalNameDict[loc.LanguageCode] = loc.LegalName ?? "";
                    firstNameDict[loc.LanguageCode] = loc.FirstName ?? "";
                    lastNameDict[loc.LanguageCode] = loc.LastName ?? "";
                }

                selectedRole = model.Roles;
            }
        }

        // ensure at least one address exists
        if (model.Addresses == null || !model.Addresses.Any())
            model.Addresses = new List<AddAddressCommand> { new() };
    }

    private void AddAddress()
    {
        model.Addresses.Add(new AddAddressCommand
        {
           
            City = "",
            AddressLine = "",
            PostalCode = "",
            CountryCode = "",
        });
    }

    private void RemoveAddress(int index)
    {
        model.Addresses.RemoveAt(index);

        // اگر هیچ آدرسی نماند، یکی جدید ایجاد کن
        if (model.Addresses.Count == 0)
            model.Addresses.Add(new AddAddressCommand());

        StateHasChanged();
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
    private Dictionary<string, string> GetLocalizationDict(string field) => field switch
    {
        "Display Name" => displayNameDict,
        "Legal Name" => legalNameDict,
        "First Name" => firstNameDict,
        "Last Name" => lastNameDict,
        _ => new Dictionary<string, string>()
    };

    private void OnLocalizationChanged(string field, Dictionary<string, string>? value)
    {
        switch (field)
        {
            case "Display Name": displayNameDict = value ?? new Dictionary<string, string>(); break;
            case "Legal Name": legalNameDict = value ?? new Dictionary<string, string>(); break;
            case "First Name": firstNameDict = value ?? new Dictionary<string, string>(); break;
            case "Last Name": lastNameDict = value ?? new Dictionary<string, string>(); break;
        }
    }


    private void Cancel() => MudDialog.Cancel();
}
