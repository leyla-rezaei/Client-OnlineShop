namespace OnlineShop.Shared.Modules.Parties.Dto
{
    public class PartyListItemDto
    {
        public Guid Id { get; set; }
        public string Type { get; set; } = default!;
        public bool IsActive { get; set; }
        public string? DisplayName { get; set; }
        public string? LegalName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
