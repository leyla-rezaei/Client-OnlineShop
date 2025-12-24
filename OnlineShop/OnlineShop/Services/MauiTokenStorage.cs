using OnlineShop.Shared.Services.Auth;

namespace OnlineShop.Services
{
    public class MauiTokenStorage : ITokenStorage
    {
        private const string TokenKey = "access_token";

        public async Task<string?> GetTokenAsync()
        {
            try
            {
                return await SecureStorage.Default.GetAsync(TokenKey);
            }
            catch { return null; }
        }

        public async Task SetTokenAsync(string token)
        {
            try
            {
                await SecureStorage.Default.SetAsync(TokenKey, token);
            }
            catch { }
        }

        public Task RemoveTokenAsync()
        {
            try
            {
                SecureStorage.Default.Remove(TokenKey);
            }
            catch { }
            return Task.CompletedTask;
        }
    }
}

