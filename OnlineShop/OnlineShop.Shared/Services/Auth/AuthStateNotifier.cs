namespace OnlineShop.Shared.Services.Auth
{
    public sealed class AuthStateNotifier : IAuthStateNotifier
    {
        public event Action? OnChange;

        public void Notify()
        {
            OnChange?.Invoke();
        }
    }
}