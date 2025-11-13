using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Settings.Dto;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Components.Parties;

public partial class LocalizationForm
{
    [Parameter] public Guid? PartyId { get; set; }
    [Parameter] public EventCallback<List<UpsertLocalizationCommand>> OnLocalizationsChanged { get; set; }

    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private PartyService PartyService { get; set; } = default!;
    [Inject] private SettingsService SettingsService { get; set; } = default!;

    private bool isLoading = true;
    private bool hasError = false;
    private string errorMessage = string.Empty;
    private string? selectedLang;
    private List<LanguageResponseDto> availableLanguages = new();
    private List<UpsertLocalizationCommand> localizations = new();
    private UpsertLocalizationCommand? editLoc;

    private bool IsEditMode => PartyId.HasValue;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            await LoadLanguagesAsync();

            if (IsEditMode)
                await LoadLocalizationsFromServerAsync();
        }
        catch (Exception ex)
        {
            hasError = true;
            errorMessage = $"Unexpected error: {ex.Message}";
        }
        finally
        {
            isLoading = false;
        }
    }

    private async Task LoadLanguagesAsync()
    {
        try
        {
            var result = await SettingsService.GetLanguagesAsync();
            availableLanguages = result.Items.ToList();

            // Debug logging
            Console.WriteLine($"[DEBUG] Loaded {availableLanguages.Count} languages from server.");
            foreach (var lang in availableLanguages)
                Console.WriteLine($" - {lang.Id}: {lang.Name}");

            selectedLang = availableLanguages.FirstOrDefault()?.Id;
        }
        catch (Exception ex)
        {
            hasError = true;
            errorMessage = $"Error loading languages: {ex.Message}";
        }
    }

    private async Task LoadLocalizationsFromServerAsync()
    {
        try
        {
            var party = await PartyService.GetPartyDetailsAsync(PartyId!.Value);
            if (party?.Localizations != null)
            {
                localizations = party.Localizations.Select(l => new UpsertLocalizationCommand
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
        catch (Exception ex)
        {
            errorMessage = $"Error loading localizations: {ex.Message}";
        }
    }

    private void StartAdd()
    {
        if (string.IsNullOrEmpty(selectedLang))
            return;

        var existing = localizations.FirstOrDefault(x => x.LanguageCode == selectedLang);
        if (existing != null)
        {
            EditLocalization(existing);
            return;
        }

        editLoc = new UpsertLocalizationCommand
        {
            Id = Guid.Empty,
            LanguageCode = selectedLang
        };
    }

    private void EditLocalization(UpsertLocalizationCommand loc)
    {
        editLoc = new UpsertLocalizationCommand
        {
            Id = loc.Id,
            LanguageCode = loc.LanguageCode,
            DisplayName = loc.DisplayName,
            LegalName = loc.LegalName,
            FirstName = loc.FirstName,
            LastName = loc.LastName
        };
    }

    private async Task SaveAsync()
    {
        if (editLoc == null || string.IsNullOrWhiteSpace(editLoc.DisplayName))
            return;

        var existing = localizations.FirstOrDefault(l => l.LanguageCode == editLoc.LanguageCode);
        if (existing != null)
        {
            existing.DisplayName = editLoc.DisplayName;
            existing.LegalName = editLoc.LegalName;
            existing.FirstName = editLoc.FirstName;
            existing.LastName = editLoc.LastName;
        }
        else
        {
            localizations.Add(editLoc);
        }

        editLoc = null;
        await OnLocalizationsChanged.InvokeAsync(localizations);
    }

    private async Task DeleteLocalization(UpsertLocalizationCommand loc)
    {
        bool? confirm = await DialogService.ShowMessageBox(
            "Delete", $"Are you sure you want to delete {loc.LanguageCode}?",
            yesText: "Yes", cancelText: "No");

        if (confirm != true)
            return;

        if (IsEditMode && loc.Id != Guid.Empty)
        {
            var success = await PartyService.RemoveLocalizationAsync(PartyId!.Value, loc.Id);
            if (success)
                await LoadLocalizationsFromServerAsync();
        }
        else
        {
            localizations.Remove(loc);
        }

        await OnLocalizationsChanged.InvokeAsync(localizations);
    }

    private void CancelEdit() => editLoc = null;
}
