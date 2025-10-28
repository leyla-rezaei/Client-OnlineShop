using OnlineShop.Shared.Modules.Parties.Enums;

namespace OnlineShop.Shared.Modules.Parties.Dto
{
    public class PartyDetailResponseDto
    {
        public Guid Id { get; init; }
        public PartyType Type { get; init; }
        public PartyRole Roles { get; init; }
        public bool IsActive { get; init; }

        public DateTime? BirthDate { get; set; }
        public string? NationalId { get; set; }

        public string? RegistrationNumber { get; set; }

        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }

        public IEnumerable<PartyLocalizationResponseDto> Localizations { get; set; }
        public IEnumerable<PartyAddressResponseDto> Addresses { get; set; }


    }
}
