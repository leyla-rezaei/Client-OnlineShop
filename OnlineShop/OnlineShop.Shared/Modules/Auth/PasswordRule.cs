namespace OnlineShop.Shared.Modules.Auth
{
    public sealed class PasswordRule
    {
        public string Description { get; }
        public bool IsValid { get; set; }

        public PasswordRule(string description, bool isValid)
        {
            Description = description;
            IsValid = isValid;
        }
    }
}
