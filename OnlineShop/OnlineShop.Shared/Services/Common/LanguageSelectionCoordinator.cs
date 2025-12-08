namespace OnlineShop.Shared.Services.Common
{
    public sealed class LanguageSelectionCoordinator
    {
        public string? CurrentLanguage { get; private set; }

        public event Action<string>? LanguageChanged;

        public Task SetLanguageAsync(string language)
        {
            if (string.IsNullOrWhiteSpace(language))
                return Task.CompletedTask;

            CurrentLanguage = language;
            LanguageChanged?.Invoke(language);

            return Task.CompletedTask;
        }
    }
}
