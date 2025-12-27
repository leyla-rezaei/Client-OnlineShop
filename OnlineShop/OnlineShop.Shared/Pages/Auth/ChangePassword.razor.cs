using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Auth;
using OnlineShop.Shared.Services.Auth;

namespace OnlineShop.Shared.Pages.Auth
{
    public partial class ChangePassword
    {
        [Inject] private BaseAuthStateProvider BaseAuth { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] private ISnackbar Snackbar { get; set; } = default!;

        private MudForm? _form;
        private bool _loading;
        private ChangePasswordModel _model = new();
        private int _strength;
        private Color _color;
        private bool _checked;

        private readonly List<PasswordRule> _rules = new()
        {

        new("at least 8 characters", false),
        new("contains uppercase letter", false),
        new("contains lowercase letter", false),
        new("contains number", false),
        new("contains special character (!@#$%)", false)
        };

        private void OnPasswordChanged(string value)
        {
            _model.NewPassword = value;
            UpdateRules(value);

            int score = _rules.Count(r => r.IsValid);
            _strength = score * 20; // max 100%

            if (score < 3)
                _color = Color.Error;
            else if (score < 5)
                _color = Color.Warning;
            else
                _color = Color.Success;
        }

        private void UpdateRules(string password)
        {
            _rules[0].IsValid = password.Length >= 8;
            _rules[1].IsValid = password.Any(char.IsUpper);
            _rules[2].IsValid = password.Any(char.IsLower);
            _rules[3].IsValid = password.Any(char.IsDigit);
            _rules[4].IsValid = password.Any(c => "!@#$%".Contains(c));
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender || _checked)
                return;

            _checked = true;

            var user = await BaseAuth.GetUserAsync(allowJsInterop: true);

            if (!user.Identity?.IsAuthenticated ?? true)
            {
                Navigation.NavigateTo("/login", true);
            }
        }

        private async Task SubmitAsync()
        {
            if (_form is null) return;

            await _form.Validate();

            if (!_form.IsValid)
                return;

            if (_model.NewPassword != _model.ConfirmPassword)
            {
                Snackbar.Add("passwords do not match", Severity.Error);
                return;
            }

            if (_rules.Any(r => !r.IsValid))
            {
                Snackbar.Add("password does not meet security requirements", Severity.Error);
                return;
            }

            _loading = true;
            try
            {
                // TODO: Call API → POST /auth/change-password
                Snackbar.Add("password changed successfully", Severity.Success);

                // Force logout
                await BaseAuth.RemoveTokenAsync();
                Navigation.NavigateTo("/login", replace: true);
            }
            finally
            {
                _loading = false;
            }
        }
    }
}
