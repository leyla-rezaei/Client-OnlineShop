using OnlineShop.Shared.Modules.Parties.Enums;

namespace OnlineShop.Shared.Modules.Parties.Dto
{
    public class PartyDetailResponseDto
    {
        public Guid Id { get; set; }
        public PartyType Type { get; set; }
        public PartyRole Roles { get; set; }
        public bool IsActive { get; set; }

        public DateTime? BirthDate { get; set; }
        public string? NationalId { get; set; }
        public string? RegistrationNumber { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }

        public IEnumerable<PartyLocalizationResponseDto> Localizations { get; set; } = [];
        public IEnumerable<PartyAddressResponseDto> Addresses { get; set; } = [];
    }
}