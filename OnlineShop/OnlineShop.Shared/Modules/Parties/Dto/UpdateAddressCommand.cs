namespace OnlineShop.Shared.Modules.Parties.Dto
{
    public class UpdateAddressCommand
    {
        public Guid PartyId { get; set; }
        public Guid AddressId { get; set; }
        public string CountryCode { get; set; } = default!;
        public string City { get; set; } = default!;
        public string AddressLine { get; set; } = default!;
        public string? PostalCode { get; set; }
        public bool IsPrimary { get; set; }
    }
}
