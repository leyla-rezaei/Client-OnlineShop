using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Modules.Settings.Dto;
using OnlineShop.Shared.Services;

namespace OnlineShop.Shared.Components.Parties.Dialogs
{
    public partial class FilterDialog
    {
        [Inject] private SettingsService SettingsService { get; set; } = default!;

        [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;

        [Parameter] public string? Term { get; set; }
        [Parameter] public PartyType? SelectedType { get; set; }
        [Parameter] public PartyRole? SelectedRole { get; set; }
        [Parameter] public bool? IsActive { get; set; }
        [Parameter] public string Lang { get; set; } 

        private List<LanguageResponseDto> languages = new();

  

        protected override async Task OnInitializedAsync()
        {
            languages = (await SettingsService.GetLanguagesAsync()).Items.ToList();
        }

        private void Cancel() => MudDialog.Cancel();

        private void Apply()
        {
            MudDialog.Close(DialogResult.Ok(GetFilterParameters()));
        }

        //private void ClearAllFilters()
        //{
        //    Term = null;
        //    SelectedType = null;
        //    SelectedRole = null;
        //    IsActive = null;
        //    Lang = null;

        //    // اعمال فوری پس از پاک کردن
        //    MudDialog.Close(DialogResult.Ok(GetFilterParameters()));
        //}

        private Dictionary<string, object?> GetFilterParameters()
        {
            return new Dictionary<string, object?>
            {
                { "Term", Term },
                { "SelectedType", SelectedType },
                { "SelectedRole", SelectedRole },
                { "IsActive", IsActive },
                { "Lang", Lang }
            };
        }
    }
}
