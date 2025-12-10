using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Services.Common;

namespace OnlineShop.Shared.Modules.Parties.ViewModels
{
    public class PartyFormViewModel : LocalizableViewModelBase<UpsertLocalizationCommand>
    {
        public PartyFormViewModel(LanguageSelectionCoordinator coordinator)
            : base(coordinator)
        { }

        public Dictionary<string, string> DisplayNameDict
        {
            get => ExtractField(l => l.DisplayName);
            set => ApplyField(value, (l, v) => l.DisplayName = v);
        }

        public Dictionary<string, string> LegalNameDict
        {
            get => ExtractField(l => l.LegalName);
            set => ApplyField(value, (l, v) => l.LegalName = v);
        }

        public Dictionary<string, string> FirstNameDict
        {
            get => ExtractField(l => l.FirstName);
            set => ApplyField(value, (l, v) => l.FirstName = v);
        }

        public Dictionary<string, string> LastNameDict
        {
            get => ExtractField(l => l.LastName);
            set => ApplyField(value, (l, v) => l.LastName = v);
        }


        public void SetDisplayName(string lang, string? value)
        {
            ApplyField(new Dictionary<string, string> { { lang, value ?? "" } },
                (loc, val) => loc.DisplayName = val);
        }

        public void SetLegalName(string lang, string? value)
        {
            ApplyField(new Dictionary<string, string> { { lang, value ?? "" } },
                (loc, val) => loc.LegalName = val);
        }

        public void SetFirstName(string lang, string? value)
        {
            ApplyField(new Dictionary<string, string> { { lang, value ?? "" } },
                (loc, val) => loc.FirstName = val);
        }

        public void SetLastName(string lang, string? value)
        {
            ApplyField(new Dictionary<string, string> { { lang, value ?? "" } },
                (loc, val) => loc.LastName = val);
        }

    }
}
