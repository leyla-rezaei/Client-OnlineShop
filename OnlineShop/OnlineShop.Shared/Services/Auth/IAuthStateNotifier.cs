namespace OnlineShop.Shared.Services.Auth
{
    public interface IAuthStateNotifier
    {
        event Action? OnChange;
        void Notify();
    }
}
