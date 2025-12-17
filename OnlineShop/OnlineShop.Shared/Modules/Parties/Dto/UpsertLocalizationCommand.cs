namespace OnlineShop.Shared.Modules.Parties.Dto
{
    public record UpsertLocalizationCommand
    {
        public Guid Id { get; init; }
        public Guid PartyId { get; init; }
        public string LanguageCode { get; init; } = default!;
        public string DisplayName { get; init; } = default!;
        public string? LegalName { get; init; }
        public string? FirstName { get; init; }
        public string? LastName { get; init; }
    }
}
