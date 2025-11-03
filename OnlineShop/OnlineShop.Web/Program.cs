using MudBlazor;
using MudBlazor.Services;
using OnlineShop.Shared.Config;
using OnlineShop.Shared.Services;
using OnlineShop.Web.Components;
using OnlineShop.Web.Services;


var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddMudServices();

// Add Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();




// HttpClient for backend API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(ApiEndpoints.BaseUrl)
});

// Add custom services
builder.Services.AddSingleton<IFormFactor, FormFactor>();
builder.Services.AddScoped<PartyService>();
builder.Services.AddScoped<SettingsService>();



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
