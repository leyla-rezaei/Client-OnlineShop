namespace OnlineShop.Shared.Modules.Parties.Dto
{
    public class UpsertLocalizationCommand
    {
        public Guid Id { get; set; }
        public Guid PartyId { get; set; }
        public string LanguageCode { get; set; } = default!;
        public string DisplayName { get; set; } = default!;
        public string? LegalName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
