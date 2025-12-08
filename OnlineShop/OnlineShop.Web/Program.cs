using MudBlazor;
using MudBlazor.Services;
using OnlineShop.Shared.Config;
using OnlineShop.Shared.Services;
using OnlineShop.Shared.Services.Common;
using OnlineShop.Shared.Services.Products;
using OnlineShop.Web.Components;
using OnlineShop.Web.Services;


var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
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

// Add Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


// HttpClient for backend API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(ApiEndpoints.BaseUrl)
});


// Add custom services
builder.Services.AddScoped<HttpClientHelper>();
builder.Services.AddScoped<LanguageSelectionCoordinator>();
builder.Services.AddScoped<IFilterService, FilterService>();
builder.Services.AddScoped<LanguageLookupProvider>();
builder.Services.AddScoped<IFilterLookupProvider, LanguageLookupProvider>();


builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddScoped<PartyService>();
builder.Services.AddScoped<SettingsService>();
//builder.Services.AddScoped<ProductsService>();
//builder.Services.AddScoped<ProductVariantsService>();
//builder.Services.AddScoped<ProductMediaCategoriesService>();



var app = builder.Build();

// Configure middleware
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Map Razor components
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddAdditionalAssemblies(typeof(OnlineShop.Shared._Imports).Assembly);


app.Run();
