using OnlineShop.Shared.Modules.Parties.Enums;

namespace OnlineShop.Shared.Modules.Parties.Dto
{
    public class CreatePartyCommand
    {
        public PartyType Type { get; set; }
        public PartyRole Roles { get; set; }
        public bool IsActive { get; set; }
        public List<PartyLocalizationResponseDto> Localizations { get; set; } = new();
    }
}
