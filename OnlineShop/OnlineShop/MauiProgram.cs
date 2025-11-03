using Microsoft.Extensions.Logging;
using OnlineShop.Services;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Config;
using MudBlazor.Services;

namespace OnlineShop
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            // Add MudBlazor services
            builder.Services.AddMudServices();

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
            builder.Services.AddScoped<PartyService>();
            builder.Services.AddScoped<SettingsService>();



#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
            builder.Logging.AddDebug();
#endif
            builder.Services.AddScoped(sp => new HttpClient
            {
                BaseAddress = new Uri(ApiEndpoints.BaseUrl)
            });

            return builder.Build();
        }
    }
}
