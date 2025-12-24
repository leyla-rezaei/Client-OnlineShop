namespace OnlineShop.Shared.Modules.Auth.Enums
{
    [Flags]
    public enum Roles
    {
        None = 0,
        Admin = 1 << 0,
        Supplier = 1 << 1,
        Staff = 1 << 2,
        Customer = 1 << 3
    }
}
