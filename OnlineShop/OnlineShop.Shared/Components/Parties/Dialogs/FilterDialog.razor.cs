using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Enums;
using OnlineShop.Shared.Modules.Settings.Dto;
using OnlineShop.Shared.Services;
using System;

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
        [Parameter] public string? lang { get; set; }

        // نگهداری کامل اطلاعات زبان‌ها
        private List<LanguageResponseDto> languages = new();

        protected override async Task OnInitializedAsync()
        {
            // فراخوانی صحیح زبان‌ها
            languages  = (List<LanguageResponseDto>)await SettingsService.GetLanguagesAsync();


            lang ??= languages.FirstOrDefault()?.Id ?? "en-US";
        }

        private void Cancel() => MudDialog.Cancel();

        private void Apply()
        {
            var parameters = new Dictionary<string, object>
            {
                { "Term", Term },
                { "SelectedType", SelectedType },
                { "SelectedRole", SelectedRole },
                { "IsActive", IsActive },
                { "Lang", lang }
            };

            MudDialog.Close(DialogResult.Ok(parameters));
        }
    }
}



















