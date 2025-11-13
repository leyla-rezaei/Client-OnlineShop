using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;

namespace OnlineShop.Shared.Components.Parties.Dialogs
{
    public partial class LocalizationDialog
    {
        [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;
        [Parameter] public UpsertLocalizationCommand? ExistingModel { get; set; }


        private UpsertLocalizationCommand _model = new();
        private MudForm _form = default!;

        private async Task Save()
        {
            await _form.Validate();
            if (!_form.IsValid)
                return;

            MudDialog.Close(DialogResult.Ok(_model));
        }


        protected override void OnInitialized()
        {
            if (ExistingModel is not null)
                _model = new UpsertLocalizationCommand
                {
                    LanguageCode = ExistingModel.LanguageCode,
                    DisplayName = ExistingModel.DisplayName,
                    FirstName = ExistingModel.FirstName,
                    LastName = ExistingModel.LastName
                };
        }

        private void Cancel() => MudDialog.Cancel();
    }

}