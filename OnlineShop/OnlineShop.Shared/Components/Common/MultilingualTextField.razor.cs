using OnlineShop.Shared.Modules.Common;
using Microsoft.AspNetCore.Components;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components.Web;
using MudBlazor;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Components.Common
{
    public partial class MultilingualTextField
    {

        [Inject] private LanguageSelectionCoordinator LanguageCoordinator { get; set; } = default!;
        // --- Parameters ---

        /// <summary>
        /// Dictionary of values per language: key = language code, value = text.
        /// </summary>

        [Parameter] public Dictionary<string, string>? Value { get; set; }

        [Parameter] public EventCallback<(string Culture, string? Value)> OnValueChanged { get; set; }

        [Parameter]
        public EventCallback<Dictionary<string, string>?> ValueChanged { get; set; }

        /// <summary>
        /// Expression for EditForm integration (optional).
        /// </summary>
        [Parameter]
        public Expression<Func<Dictionary<string, string>?>>? ValueExpression { get; set; }

        /// <summary>
        /// List of available languages for the dropdown.
        /// </summary>
        [Parameter]
        public IReadOnlyList<LanguageOption> Languages { get; set; } = Array.Empty<LanguageOption>();

        /// <summary>
        /// Default language code (e.g., "fa-IR", "en-US").
        /// </summary>
        [Parameter]
        public string? DefaultLanguage { get; set; }

        /// <summary>
        /// Label for the text field (e.g., "Title", "Description").
        /// </summary>
        [Parameter]
        public string? Label { get; set; }

        /// <summary>
        /// Label for the language dropdown (e.g., "Language").
        /// </summary>
        [Parameter]
        public string? LanguageLabel { get; set; } = "Language";

        /// <summary>
        /// If true, the text field is read-only.
        /// </summary>
        [Parameter]
        public bool ReadOnly { get; set; }


        /// <summary>
        /// defualt variant is Outlined
        /// </summary>
        [Parameter]
        public Variant Variant { get; set; } = Variant.Outlined;

        // --- Private state ---

        private string? _selectedLanguage;
        private string? _currentText;

        protected override void OnInitialized()
        {
            // subscribe for cross-component language sync
            LanguageCoordinator.LanguageChanged += OnExternalLanguageChanged;

            // init selected language: coordinator -> default -> first language
            _selectedLanguage =
                LanguageCoordinator.CurrentLanguage
                ?? DefaultLanguage
                ?? Languages.FirstOrDefault()?.Code;

            if (_selectedLanguage is not null)
            {
                LoadCurrentText(_selectedLanguage);
            }
        }

        public void Dispose()
        {
            LanguageCoordinator.LanguageChanged -= OnExternalLanguageChanged;
        }

        private void OnExternalLanguageChanged(string language)
        {
            if (language == _selectedLanguage)
                return;

            _selectedLanguage = language;
            LoadCurrentText(language);

            InvokeAsync(StateHasChanged);
        }

        private void LoadCurrentText(string language)
        {
            if (Value is not null && Value.TryGetValue(language, out var existing))
                _currentText = existing;
            else
                _currentText = string.Empty;
        }

        private async Task OnLanguageChanged(string language)
        {
            // قبل از عوض کردن زبان، مقدار فعلی رو توی دیکشنری ذخیره کن
            await PersistCurrentTextAsync();

            _selectedLanguage = language;
            LoadCurrentText(language);

            // بقیه‌ی کامپوننت‌ها رو هم آپدیت کن
            await LanguageCoordinator.SetLanguageAsync(language);

            await InvokeAsync(StateHasChanged);
        }

        private async Task OnTextBlur(FocusEventArgs _)
        {
            // وقتی کاربر از فیلد بیرون می‌آد، مقدار رو توی دیکشنری ذخیره کن
            await PersistCurrentTextAsync();
        }


        private async Task PersistCurrentTextAsync()
        {
            if (_selectedLanguage is null)
                return;

            if (Value is null)
                Value = new Dictionary<string, string>();

            Value[_selectedLanguage] = _currentText ?? string.Empty;

            if (ValueChanged.HasDelegate)
                await ValueChanged.InvokeAsync(Value);

            if (OnValueChanged.HasDelegate)
                await OnValueChanged.InvokeAsync((_selectedLanguage!, _currentText));
        }

    }
}
