using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Auth;
using OnlineShop.Shared.Modules.Auth.Dto;
using OnlineShop.Shared.Modules.Auth.Enums;
using OnlineShop.Shared.Services.Auth;

namespace OnlineShop.Shared.Pages.Auth
{
    public partial class AdminRegister
    {
        [Inject] private AuthService AuthService { get; set; } = default!;

        private MudForm _form = default!;
        private string _partyIdInput = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private Roles _selectedRole = Roles.Customer;

        private bool _isProcessing;
        private string _errorMessage = string.Empty;
        private string _successMessage = string.Empty;

        private bool _passwordVisible;
        private InputType _passwordInputType = InputType.Password;
        private string _passwordIcon = Icons.Material.Filled.VisibilityOff;

        protected override string? Policy => AuthPolicies.AdminOnly;
        private void TogglePasswordVisibility()
        {
            _passwordVisible = !_passwordVisible;
            _passwordInputType = _passwordVisible ? InputType.Text : InputType.Password;
            _passwordIcon = _passwordVisible
                ? Icons.Material.Filled.Visibility
                : Icons.Material.Filled.VisibilityOff;
        }

        private async Task HandleRegisterAsync()
        {
            _errorMessage = string.Empty;
            _successMessage = string.Empty;

            await _form.Validate();
            if (!_form.IsValid)
                return;

            if (!Guid.TryParse(_partyIdInput, out var partyId))
            {
                _errorMessage = "party id must be a valid id.";
                return;
            }

            _isProcessing = true;

            try
            {
                var request = new AdminCreateUserRequest
                {
                    PartyId = partyId,
                    Email = _email,
                    Password = _password,
                    Roles = _selectedRole
                };

                var result = await AuthService.RegisterAsync(request);

                if (result is not null)
                {
                    _successMessage = "user registered successfully.";
                    _partyIdInput = _email = _password = string.Empty;
                    _selectedRole = Roles.Customer;
                }
            }
            catch (Exception ex)
            {
                _errorMessage = ex.Message;
            }
            finally
            {
                _isProcessing = false;
            }
        }
    }

}
