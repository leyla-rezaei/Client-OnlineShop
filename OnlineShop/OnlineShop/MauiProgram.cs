using Microsoft.Extensions.Logging;
using MudBlazor;
using MudBlazor.Services;
using OnlineShop.Services;
using OnlineShop.Shared.Config;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Services.Auth;
using OnlineShop.Shared.Services.Common;
using OnlineShop.Shared.Services.Products;

namespace OnlineShop
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            // Add MudBlazor services
            // builder.Services.AddMudServices();
            builder.Services.AddMudServices(config =>
            {
                config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.TopRight;
                config.SnackbarConfiguration.PreventDuplicates = false;
                config.SnackbarConfiguration.NewestOnTop = false;
                config.SnackbarConfiguration.ShowCloseIcon = true;
                config.SnackbarConfiguration.VisibleStateDuration = 10000;
                config.SnackbarConfiguration.HideTransitionDuration = 500;
                config.SnackbarConfiguration.ShowTransitionDuration = 500;
                config.SnackbarConfiguration.SnackbarVariant = Variant.Filled;
                config.SnackbarConfiguration.RequireInteraction = false;
                config.SnackbarConfiguration.MaxDisplayedSnackbars = 3;
            });

            // Add services to the container.
            builder.Services.AddMauiBlazorWebView();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });


            // Add device-specific services used by the Client.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            builder.Services.AddScoped<HttpClientHelper>();
            builder.Services.AddScoped<LanguageSelectionCoordinator>();
            builder.Services.AddScoped<IFilterService, FilterService>();
            builder.Services.AddScoped<LanguageLookupProvider>();
            builder.Services.AddScoped<IFilterLookupProvider, LanguageLookupProvider>();

            builder.Services.AddSingleton<ITokenStorage, MauiTokenStorage>();
            builder.Services.AddSingleton<BaseAuthStateProvider>();
            builder.Services.AddSingleton<IAuthService, AuthService>();

            builder.Services.AddHttpClient("ApiClient", client =>
            {
                client.BaseAddress = new Uri(ApiEndpoints.BaseUrl);
            });

            builder.Services.AddScoped<PartyService>();
            builder.Services.AddScoped<SettingsService>();
            builder.Services.AddScoped<ProductsService>();
            builder.Services.AddScoped<ProductVariantsService>();
            builder.Services.AddScoped<ProductMediaCategoriesService>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
