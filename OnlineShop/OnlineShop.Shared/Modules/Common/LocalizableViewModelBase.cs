using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Settings.Dto;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Modules.Common
{
        public abstract class LocalizableViewModelBase<TLocalization> : IDisposable
            where TLocalization : UpsertLocalizationCommand, new()
        {
        public List<LanguageResponseDto> AvailableLanguages { get; private set; } = new();
        public string SelectedLanguage { get; private set; } = "en-US";

            protected Dictionary<string, TLocalization> Localizations { get; private set; } = new();

            protected readonly LanguageSelectionCoordinator Coordinator;

            public event Action? StateChanged;

            protected LocalizableViewModelBase(LanguageSelectionCoordinator coordinator)
            {
                Coordinator = coordinator;
                Coordinator.LanguageChanged += OnCoordinatorLanguageChanged;
            }

            public async Task InitializeAsync(IEnumerable<LanguageResponseDto> langs)
            {
                AvailableLanguages = langs.Where(l => !l.IsArchived).ToList();

                if (!AvailableLanguages.Any())
                    return;

                SelectedLanguage = AvailableLanguages.FirstOrDefault(l => l.Id == "en-US")?.Id
                                   ?? AvailableLanguages.First().Id;

                foreach (var lang in AvailableLanguages)
                    Localizations.TryAdd(lang.Id, new TLocalization { LanguageCode = lang.Id });

                await Coordinator.SetLanguageAsync(SelectedLanguage);
            }

            protected Dictionary<string, string> ExtractField(Func<TLocalization, string?> selector)
            {
                return Localizations.ToDictionary(k => k.Key, v => selector(v.Value) ?? "");
            }

            protected void ApplyField(Dictionary<string, string>? dict, Action<TLocalization, string> setter)
            {
                if (dict == null) return;

                foreach (var kv in dict)
                {
                    if (!Localizations.TryGetValue(kv.Key, out var loc))
                    {
                        loc = new TLocalization { LanguageCode = kv.Key };
                        Localizations[kv.Key] = loc;
                    }

                    setter(loc, kv.Value ?? "");
                }
            }

            public IEnumerable<TLocalization> GetValues() => Localizations.Values;

            public async Task SetLanguageAsync(string lang)
            {
                if (string.IsNullOrWhiteSpace(lang))
                    return;

                SelectedLanguage = lang;
                await Coordinator.SetLanguageAsync(lang);
                StateChanged?.Invoke();
            }

            private void OnCoordinatorLanguageChanged(string lang)
            {
                if (SelectedLanguage != lang)
                {
                    SelectedLanguage = lang;
                    StateChanged?.Invoke();
                }
            }

            public void Dispose()
            {
                Coordinator.LanguageChanged -= OnCoordinatorLanguageChanged;
            }
        }
    }

