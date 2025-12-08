using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Parties.Dto;


namespace OnlineShop.Shared.Components.Parties.Dialogs
{
    public partial class AddressDialog
    {
    [CascadingParameter] private IMudDialogInstance MudDialog { get; set; } = default!;
        [Parameter] public AddAddressCommand? ExistingModel { get; set; }

        private AddAddressCommand _model = new();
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
                _model = new AddAddressCommand
                {
                    Id = ExistingModel.Id,
                    City = ExistingModel.City,
                    AddressLine = ExistingModel.AddressLine,
                    PostalCode = ExistingModel.PostalCode,
                    CountryCode = ExistingModel.CountryCode,
                    IsPrimary = ExistingModel.IsPrimary
                };
      
            else
            {
                // ایجاد: آیدی جدید تولید شود
                _model = new AddAddressCommand
                {
                    Id = Guid.NewGuid()
                };
            }
        }

        private void Cancel() => MudDialog.Cancel();
    }
}
