using OnlineShop.Shared.Modules.Parties.Enums;

namespace OnlineShop.Shared.Modules.Parties.ViewModels
{
    public class PartyFormViewModel
    {
        public PartyType Type { get; set; }
        public bool IsActive { get; set; }

        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
    }
}
