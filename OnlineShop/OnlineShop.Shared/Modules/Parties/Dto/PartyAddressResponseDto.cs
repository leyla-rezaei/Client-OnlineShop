namespace OnlineShop.Shared.Modules.Parties.Dto
{
    public class PartyAddressResponseDto
    {
        public Guid Id { get; set; }
        public string? CountryCode { get; set; }
        public string? City { get; set; }
        public string? AddressLine { get; set; }
        public string? PostalCode { get; set; }
        public bool IsPrimary { get; set; }
    }
}
