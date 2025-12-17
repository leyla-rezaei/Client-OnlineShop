using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Modules.Parties.ViewModels
{
    public class PartyFormViewModel : LocalizableViewModelBase<UpsertLocalizationCommand>
    {
        public PartyFormViewModel(LanguageSelectionCoordinator coordinator)
            : base(coordinator) { }

        protected override UpsertLocalizationCommand CreateEmptyLocalization(string language)
        {
            return new UpsertLocalizationCommand
            {
                LanguageCode = language,
                DisplayName = "",
                LegalName = "",
                FirstName = "",
                LastName = ""
            };
        }

        public Dictionary<string, string> DisplayNameDict
        {
            get => ExtractField(l => l.DisplayName ?? "");
            set => ApplyFieldImmutable(value, (l, v) => l with { DisplayName = v });
        }

        public Dictionary<string, string> LegalNameDict
        {
            get => ExtractField(l => l.LegalName ?? "");
            set => ApplyFieldImmutable(value, (l, v) => l with { LegalName = v });
        }

        public Dictionary<string, string> FirstNameDict
        {
            get => ExtractField(l => l.FirstName ?? "");
            set => ApplyFieldImmutable(value, (l, v) => l with { FirstName = v });
        }

        public Dictionary<string, string> LastNameDict
        {
            get => ExtractField(l => l.LastName ?? "");
            set => ApplyFieldImmutable(value, (l, v) => l with { LastName = v });
        }

        public IEnumerable<UpsertLocalizationCommand> GetValues() => Localizations.Values;

        // Helper methods for setting one by one
        public void SetDisplayName(string lang, string? value) =>
            ApplyFieldImmutable(new Dictionary<string, string> { { lang, value ?? "" } }, (l, v) => l with { DisplayName = v });

        public void SetLegalName(string lang, string? value) =>
            ApplyFieldImmutable(new Dictionary<string, string> { { lang, value ?? "" } }, (l, v) => l with { LegalName = v });

        public void SetFirstName(string lang, string? value) =>
            ApplyFieldImmutable(new Dictionary<string, string> { { lang, value ?? "" } }, (l, v) => l with { FirstName = v });

        public void SetLastName(string lang, string? value) =>
            ApplyFieldImmutable(new Dictionary<string, string> { { lang, value ?? "" } }, (l, v) => l with { LastName = v });
    }
}



