using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Services.Common;

public abstract class LocalizableViewModelBase<TLocalization> : IDisposable
{
    private readonly Dictionary<string, TLocalization> _localizations = new();
    private string? _selectedLanguage;

    protected readonly LanguageSelectionCoordinator LanguageCoordinator;

    public event Action? StateChanged;

    public string SelectedLanguage
    {
        get => _selectedLanguage ?? LanguageCoordinator.CurrentLanguage ?? "en-US";
        set => _selectedLanguage = value;
    }

    protected LocalizableViewModelBase(LanguageSelectionCoordinator coordinator)
    {
        LanguageCoordinator = coordinator ?? throw new ArgumentNullException(nameof(coordinator));
        LanguageCoordinator.LanguageChanged += OnExternalLanguageChanged;
    }

    protected abstract TLocalization CreateEmptyLocalization(string language);

    public IReadOnlyDictionary<string, TLocalization> Localizations => _localizations;

    protected Dictionary<string, string> ExtractField(Func<TLocalization, string> getter)
    {
        return _localizations.ToDictionary(kv => kv.Key, kv => getter(kv.Value));
    }

    public void ApplyFieldImmutable(Dictionary<string, string> values, Func<TLocalization, string, TLocalization> setter)
    {
        foreach (var kv in values)
        {
            if (_localizations.TryGetValue(kv.Key, out var existing))
            {
                _localizations[kv.Key] = setter(existing, kv.Value);
            }
            else
            {
                _localizations[kv.Key] = setter(CreateEmptyLocalization(kv.Key), kv.Value);
            }
        }

        StateChanged?.Invoke();
    }

    public TLocalization GetLocalization(string language)
    {
        if (!_localizations.TryGetValue(language, out var loc))
        {
            loc = CreateEmptyLocalization(language);
            _localizations[language] = loc;
        }
        return loc;
    }

    public void RemoveLocalization(string language)
    {
        if (_localizations.ContainsKey(language))
        {
            _localizations.Remove(language);
            StateChanged?.Invoke();
        }
    }

    public Task InitializeAsync(IEnumerable<LanguageOption> languages)
    {
        foreach (var lang in languages)
        {
            if (!_localizations.ContainsKey(lang.Code))
            {
                _localizations[lang.Code] = CreateEmptyLocalization(lang.Code);
            }
        }

        StateChanged?.Invoke();
        return Task.CompletedTask;
    }

    protected virtual void OnExternalLanguageChanged(string language)
    {
        StateChanged?.Invoke();
    }

    public void Dispose()
    {
        LanguageCoordinator.LanguageChanged -= OnExternalLanguageChanged;
    }

    /// <summary>
    /// This method is added so that the child class can update a Localization
    /// without having to access _localizations directly
    /// </summary>
    protected void SetLocalization(string language, TLocalization localization)
    {
        _localizations[language] = localization;
        StateChanged?.Invoke();
    }
}
