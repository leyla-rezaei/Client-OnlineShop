using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Components.Parties;
public partial class PartyForm
{
    [Parameter] public Guid? PartyId { get; set; }
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private PartyService PartyService { get; set; } = default!;
    [Inject] private SettingsService SettingsService { get; set; } = default!;

    private CreatePartyCommand model = new();

    protected override async Task OnInitializedAsync()
    {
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
                    Localizations = party.Localizations?.Select(l => new UpsertLocalizationCommand
                    {
                        Id = l.Id,
                        LanguageCode = l.LanguageCode,
                        DisplayName = l.DisplayName,
                        LegalName = l.LegalName,
                        FirstName = l.FirstName,
                        LastName = l.LastName
                    }).ToList() ?? new(),
                    Addresses = party.Addresses?.Select(a => new AddAddressCommand
                    {
                        Id = a.Id,
                        City = a.City,
                        AddressLine = a.AddressLine,
                        PostalCode = a.PostalCode,
                        CountryCode = a.CountryCode,
                        IsPrimary = a.IsPrimary
                    }).ToList() ?? new()
                };
            }
        }
        else
        {
            model = new CreatePartyCommand
            {
                IsActive = true,
                Localizations = new(),
                Addresses = new()
            };
        }
    }

    private async Task OnLocalizationsChanged(List<UpsertLocalizationCommand> locs)
    {
        model.Localizations = locs;
    }

    private void OnAddressesChanged(List<AddAddressCommand> addresses)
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
            model.Localizations = party.Localizations.Select(l => new UpsertLocalizationCommand
            {
                Id = l.Id,
                LanguageCode = l.LanguageCode,
                DisplayName = l.DisplayName,
                LegalName = l.LegalName,
                FirstName = l.FirstName,
                LastName = l.LastName
            }).ToList();
        }
    }

    private void Cancel() => MudDialog.Cancel();
}

