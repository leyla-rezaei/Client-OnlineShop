using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Services.Auth;

namespace OnlineShop.Shared.Pages.Auth
{
    public partial class Login
    {
        [Inject] private AuthService AuthService { get; set; } = default!;
        [Inject] private BaseAuthStateProvider BaseAuth { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] AuthStateNotifier AuthNotifier { get; set; } = default!;

        private MudForm _form = default!;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private bool _isProcessing;
        private string _errorMessage = string.Empty;
        private bool _passwordVisible;
        private InputType _passwordInputType = InputType.Password;
        private string _passwordIcon = Icons.Material.Filled.VisibilityOff;

        protected override async Task OnInitializedAsync()
        {
            var user = await BaseAuth.GetUserAsync(allowJsInterop: false);
            if (user.Identity?.IsAuthenticated == true)
            {
                Navigation.NavigateTo("/", true);
            }
        }

        private void TogglePasswordVisibility()
        {
            _passwordVisible = !_passwordVisible;
            _passwordInputType = _passwordVisible ? InputType.Text : InputType.Password;
            _passwordIcon = _passwordVisible
                ? Icons.Material.Filled.Visibility
                : Icons.Material.Filled.VisibilityOff;
        }

        private async Task HandleLoginAsync()
        {
            _errorMessage = string.Empty;

            await _form.Validate();
            if (!_form.IsValid)
                return;

            _isProcessing = true;

            try
            {
                var result = await AuthService.LoginAsync(_email, _password);

                if (result is null)
                {
                    _errorMessage = "Invalid email or password.";
                    return;
                }

                await BaseAuth.SetTokenAsync(result.AccessToken);
                AuthNotifier.Notify();
                Navigation.NavigateTo("/", replace: true);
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
