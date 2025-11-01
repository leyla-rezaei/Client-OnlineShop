using OnlineShop.Shared.Modules.Parties.Dto;
using OnlineShop.Shared.Modules.Parties.Enums;

namespace OnlineShop.Shared.Modules.Parties.ViewModels
{
    public class PartyFormViewModel
    {
        public Guid? Id { get; set; }
        public bool IsActive { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        public PartyRole Roles { get; set; } = PartyRole.None;
        public List<UpsertLocalizationCommand> Localizations { get; set; } = new();
        public List<AddAddressCommand>? Addresses { get; set; }

        public PartyType Type
        {
            get => (PartyType)TypeValue;
            set => TypeValue = (int)value;
        }

        public int TypeValue { get; set; }

    }
}
