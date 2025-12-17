using Microsoft.Playwright;
using OnlineShop.Shared.Modules.Products.Enums;

namespace OnlineShop.E2ETests.Products
{
   
        public class ProductsE2E : IAsyncLifetime
        {
            private IPlaywright _playwright;
            private IBrowser _browser;
            private IBrowserContext _context;
            private IPage _page;

            private string FrontendUrl = "https://localhost:7272";
            private string BackendUrl = "https://localhost:7161/api";

            public async Task InitializeAsync()
            {
                _playwright = await Playwright.CreateAsync();
                _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
                _context = await _browser.NewContextAsync(new BrowserNewContextOptions { IgnoreHTTPSErrors = true });
                _page = await _context.NewPageAsync();
            }

            public async Task DisposeAsync()
            {
                await _page.CloseAsync();
                await _context.CloseAsync();
                await _browser.CloseAsync();
                _playwright?.Dispose();
            }

            private async Task<string[]> GetLanguagesAsync()
            {
                var reqCtx = await _playwright.APIRequest.NewContextAsync(new() { BaseURL = BackendUrl, IgnoreHTTPSErrors = true });
                var res = await reqCtx.GetAsync("/settings/languages");
                var json = await res.JsonAsync<List<dynamic>>();
                return json?.Select(l => (string)l.id).ToArray() ?? new[] { "en" };
            }

            private dynamic CreateProductData(string[] langs)
            {
                var ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                var multiLang = new Dictionary<string, dynamic>();
                foreach (var lang in langs)
                    multiLang[lang] = new { Title = $"Product-{ts}-{lang}", Description = "Description" };

                return new
                {
                    Code = $"P-{ts}",
                    Status = ProductStatus.Draft,
                    IsVisible = true,
                    Languages = langs,
                    MultiLang = multiLang
                };
            }

            [Fact]
            public async Task FullProductsCrudTest()
            {
                var langs = await GetLanguagesAsync();
                var data = CreateProductData(langs);

                // --- Go to products page ---
                await _page.GotoAsync($"{FrontendUrl}/products");

                // --- Create Product ---
                await _page.GetByRole(AriaRole.Button, new() { Name = "New Product" }).ClickAsync();
                await _page.GetByLabel("Code").FillAsync(data.Code);
                foreach (var lang in data.Languages)
                    await _page.GetByLabel($"Title ({lang})").FillAsync(data.MultiLang[lang].Title);
                await _page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();

                // Verify in UI
                Assert.True(await _page.Locator($"text={data.MultiLang["en"].Title}").IsVisibleAsync());

                // --- API Validation ---
                var reqCtx = await _playwright.APIRequest.NewContextAsync(new() { BaseURL = BackendUrl, IgnoreHTTPSErrors = true });
                var apiRes = await reqCtx.GetAsync($"/products/search?term={data.Code}");
                var products = await apiRes.JsonAsync<List<dynamic>>();
                Assert.Contains(products, p => p.code == data.Code);

                var productId = Guid.Parse(products[0].id.ToString());

                // --- Update Product via UI ---
                await _page.Locator($"text={data.MultiLang["en"].Title}")
                           .Locator("xpath=..")
                           .GetByRole(AriaRole.Button, new() { Name = "Edit" })
                           .ClickAsync();
                var newCode = data.Code + "-Updated";
                await _page.GetByLabel("Code").FillAsync(newCode);
                await _page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();

                // --- Publish & Toggle Visibility ---
                await _page.Locator($"text={data.MultiLang["en"].Title}")
                           .Locator("xpath=..")
                           .GetByRole(AriaRole.Button, new() { Name = "Publish" })
                           .ClickAsync();
                await _page.Locator($"text={data.MultiLang["en"].Title}")
                           .Locator("xpath=..")
                           .GetByRole(AriaRole.Button, new() { Name = "Delete" })
                           .ClickAsync();
                await _page.GetByRole(AriaRole.Button, new() { Name = "delete" }).ClickAsync();
            }
        }
    }





