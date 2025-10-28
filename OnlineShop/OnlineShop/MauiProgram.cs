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
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMudServices();
            builder.Services.AddMauiBlazorWebView();
            // Add device-specific services used by the Client.Shared project
            builder.Services.AddSingleton<IFormFactor, FormFactor>();
            builder.Services.AddScoped<IDialogService, MudDialogService>();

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
