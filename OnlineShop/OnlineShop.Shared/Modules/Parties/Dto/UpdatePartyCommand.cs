using OnlineShop.Shared.Modules.Parties.Enums;

namespace OnlineShop.Shared.Modules.Parties.Dto
{
    public class UpdatePartyCommand
    {
        public Guid PartyId { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? NationalId { get; set; }
        public DateTime? BirthDate { get; set; }
        public bool IsActive { get; set; }
        public PartyRole Roles { get; set; }
        public List<AddAddressCommand>? Addresses { get; set; }
        public List<UpsertLocalizationCommand> Localizations { get; set; } = new();
    }
}
