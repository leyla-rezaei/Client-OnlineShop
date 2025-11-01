namespace OnlineShop.Shared.Modules.Parties.Dto
{
    public class AddAddressCommand
    {
        public Guid Id { get; set; }
        public Guid PartyId { get; set; }
        public string? CountryCode { get; set; }
        public string? City { get; set; }
        public string? AddressLine { get; set; }
        public string? PostalCode { get; set; }
        public bool IsPrimary { get; set; }
    }
}
