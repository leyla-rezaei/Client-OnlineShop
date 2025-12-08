using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Components.Parties;

public partial class PartyForm
{
    [Inject] PartyService PartyService { get; set; } = default!;
    [Inject] SettingsService SettingsService { get; set; } = default!;
    [Inject] ISnackbar Snackbar { get; set; } = default!;

    [Parameter] public Guid? PartyId { get; set; }
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

    private record RoleOption(PartyRole Value, string Label);
    private List<LanguageOption> languages = new();
    private string selectedLanguage = "en-US";
    private PartyRole selectedRole = PartyRole.None;
    private CreatePartyCommand model = new();

    private Dictionary<string, string> displayNameDict = new();
    private Dictionary<string, string> legalNameDict = new();
    private Dictionary<string, string> firstNameDict = new();
    private Dictionary<string, string> lastNameDict = new();

    protected override async Task OnInitializedAsync()
    {
        // 1️⃣ Load available languages from the server
        var langResult = await SettingsService.GetLanguagesAsync();
        languages = langResult.Items
            .Where(l => !string.IsNullOrWhiteSpace(l.Id))
            .Select(l => new LanguageOption(l.Id, l.Name))
            .ToList();

        selectedLanguage = languages.FirstOrDefault()?.Code ?? "en-US";

        if (PartyId.HasValue)
        {
            // 2️⃣ Load existing party details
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
                    Addresses = party.Addresses?.Select(a => new AddAddressCommand
                    {
                        Id = a.Id,
                        City = a.City,
                        AddressLine = a.AddressLine,
                        PostalCode = a.PostalCode,
                        CountryCode = a.CountryCode,
                        IsPrimary = a.IsPrimary
                    }).ToList() ?? new(),
                    Localizations = new List<UpsertLocalizationCommand>()
                };

                // 3️⃣ Fill localizations for all languages
                foreach (var lang in languages)
                {
                    var loc = party.Localizations?.FirstOrDefault(l => l.LanguageCode == lang.Code);
                    model.Localizations.Add(new UpsertLocalizationCommand
                    {
                        Id = loc?.Id ?? Guid.Empty,
                        LanguageCode = lang.Code,
                        DisplayName = loc?.DisplayName ?? "",
                        LegalName = loc?.LegalName ?? "",
                        FirstName = loc?.FirstName ?? "",
                        LastName = loc?.LastName ?? ""
                    });
                }
            }
        }
        else
        {
            // 4️⃣ Initialize new party
            model = new CreatePartyCommand
            {
                Type = Enum.GetValues<PartyType>().Cast<PartyType>().First(),
                IsActive = true,
                Addresses = new(),
                Localizations = languages
                    .Where(l => !string.IsNullOrWhiteSpace(l.Code))
                    .Select(l => new UpsertLocalizationCommand
                    {
                        LanguageCode = l.Code,
                        DisplayName = "",
                        LegalName = "",
                        FirstName = "",
                        LastName = ""
                    })
                    .ToList()
            };
        }

        // 5️⃣ Initialize dictionaries from Localizations
        displayNameDict = model.Localizations.ToDictionary(l => l.LanguageCode!, l => l.DisplayName ?? "");
        legalNameDict = model.Localizations.ToDictionary(l => l.LanguageCode!, l => l.LegalName ?? "");
        firstNameDict = model.Localizations.ToDictionary(l => l.LanguageCode!, l => l.FirstName ?? "");
        lastNameDict = model.Localizations.ToDictionary(l => l.LanguageCode!, l => l.LastName ?? "");

        // 6️⃣ Ensure UI updates after async data load
        StateHasChanged();
    }

    private async Task OnLocalizationsChanged(List<UpsertLocalizationCommand> locs)
    {
        model.Localizations = locs;
    }

    private void OnAddressesChanged(List<AddAddressCommand> addresses)
    {
        model.Addresses = addresses;
    }

    private bool GetRoleChecked(PartyRole role) => model.Roles.HasFlag(role);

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
            {
                await RefreshLocalizationsAsync();
                MudDialog.Close(DialogResult.Ok(true));
            }
            else
            {
                Snackbar.Add("Error updating party.", Severity.Error);
            }
        }
        else
        {
            var newId = await PartyService.CreatePartyAsync(model);
            if (newId != null)
                MudDialog.Close(DialogResult.Ok(true));
        }
    }

    private async Task RefreshLocalizationsAsync()
    {
        if (!PartyId.HasValue)
            return;

        var party = await PartyService.GetPartyDetailsAsync(PartyId.Value);
        if (party?.Localizations != null)
        {
            model.Localizations = party.Localizations
                .Where(l => !string.IsNullOrEmpty(l.LanguageCode))
                .Select(l => new UpsertLocalizationCommand
                {
                    Id = l.Id,
                    LanguageCode = l.LanguageCode,
                    DisplayName = l.DisplayName,
                    LegalName = l.LegalName,
                    FirstName = l.FirstName,
                    LastName = l.LastName
                })
                .ToList();

            displayNameDict = model.Localizations.ToDictionary(l => l.LanguageCode!, l => l.DisplayName ?? "");
            legalNameDict = model.Localizations.ToDictionary(l => l.LanguageCode!, l => l.LegalName ?? "");
            firstNameDict = model.Localizations.ToDictionary(l => l.LanguageCode!, l => l.FirstName ?? "");
            lastNameDict = model.Localizations.ToDictionary(l => l.LanguageCode!, l => l.LastName ?? "");
        }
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
