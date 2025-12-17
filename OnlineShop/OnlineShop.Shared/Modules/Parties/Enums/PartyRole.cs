namespace OnlineShop.Shared.Modules.Parties.Enums
{
    [Flags]
    public enum PartyRole
    {
        None = 0,
        Customer = 1 << 0,
        Supplier = 1 << 1,
        Staff = 1 << 2,
        User = 1 << 3
    }
}
