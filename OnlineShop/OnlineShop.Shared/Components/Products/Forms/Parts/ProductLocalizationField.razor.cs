using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.ViewModels;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Components.Products.Forms.Parts
{
    public partial class ProductLocalizationField : ComponentBase, IDisposable
    {
        [Inject] private LanguageSelectionCoordinator LanguageCoordinator { get; set; } = default!;

        [Parameter, EditorRequired] public ProductFormViewModel ViewModel { get; set; } = default!;
        [Parameter, EditorRequired] public List<LanguageOption> Languages { get; set; } = new();
        [Parameter] public string? DefaultLanguage { get; set; }
        [Parameter] public Variant Variant { get; set; } = Variant.Outlined;

        protected override async Task OnInitializedAsync()
        {
            DefaultLanguage ??= Languages.FirstOrDefault()?.Code;

            ViewModel.StateChanged += StateHasChanged;

            await ViewModel.InitializeAsync(Languages);

            if (string.IsNullOrWhiteSpace(LanguageCoordinator.CurrentLanguage)
                && !string.IsNullOrWhiteSpace(DefaultLanguage))
            {
                await LanguageCoordinator.SetLanguageAsync(DefaultLanguage);
            }
        }

        /* ---------------------------
         * Bindings (Dictionary pattern)
         * --------------------------- */

        private Dictionary<string, string> TitleValues
        {
            get => ViewModel.TitleDict;
            set
            {
                foreach (var kv in value)
                    ViewModel.SetTitle(kv.Key, kv.Value);
            }
        }

        private Dictionary<string, string> SlugValues
        {
            get => ViewModel.SlugDict;
            set
            {
                foreach (var kv in value)
                    ViewModel.SetSlug(kv.Key, kv.Value);
            }
        }

        private Dictionary<string, string> SubtitleValues
        {
            get => ViewModel.SubtitleDict;
            set
            {
                foreach (var kv in value)
                    ViewModel.SetSubtitle(kv.Key, kv.Value);
            }
        }

        private Dictionary<string, string> DescriptionValues
        {
            get => ViewModel.DescriptionDict;
            set
            {
                foreach (var kv in value)
                    ViewModel.SetDescription(kv.Key, kv.Value);
            }
        }

        public void Dispose()
        {
            ViewModel.StateChanged -= StateHasChanged;
        }
    }
}
