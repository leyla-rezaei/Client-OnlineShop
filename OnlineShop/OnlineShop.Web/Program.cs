using MudBlazor;
using MudBlazor.Services;
using OnlineShop.Shared.Config;
using OnlineShop.Shared.Services;
using OnlineShop.Web.Components;
using OnlineShop.Web.Services;
using IDialogService = OnlineShop.Shared.Services.IDialogService;

var builder = WebApplication.CreateBuilder(args);

// Add Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add MudBlazor
builder.Services.AddMudServices();
builder.Services.AddScoped<IDialogService, MudDialogService>();

// HttpClient for backend API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(ApiEndpoints.BaseUrl)
});

// Add custom services
builder.Services.AddSingleton<IFormFactor, FormFactor>();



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
