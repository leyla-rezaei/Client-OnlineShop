namespace OnlineShop.Shared.Services.Auth
{
    public interface ITokenStorage
    {
        Task<string?> GetTokenAsync();
        Task SetTokenAsync(string token);
        Task RemoveTokenAsync();
    }
}
