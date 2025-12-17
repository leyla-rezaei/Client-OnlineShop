using Microsoft.Playwright;

namespace OnlineShop.E2ETests.Products
{
 
        public class ProductVariantsE2E : IAsyncLifetime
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

        private async Task<Guid> CreateTestProductAsync()
        {
            var reqCtx = await _playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = BackendUrl,
                IgnoreHTTPSErrors = true
            });

            var ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            // استفاده از JsonRequestBody
            var res = await reqCtx.PostAsync("/products", new()
            {
                DataObject = new { code = $"P-{ts}", status = 0 }
            });

            var product = await res.JsonAsync<dynamic>();
            return Guid.Parse(product.id.ToString());
        }

        [Fact]
            public async Task FullVariantsTest()
            {
                var productId = await CreateTestProductAsync();

                // --- Create Variant ---
                await _page.GotoAsync($"{FrontendUrl}/products");
                await _page.Locator($"text=P-{productId}").Locator("xpath=..")
                    .GetByRole(AriaRole.Button, new() { Name = "Manage Variants" }).ClickAsync();
                await _page.GetByRole(AriaRole.Button, new() { Name = "Add Variant" }).ClickAsync();
                await _page.GetByLabel("Title").FillAsync("Variant 1");
                await _page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();

                // --- Prices ---
                await _page.GetByRole(AriaRole.Button, new() { Name = "Add Price" }).ClickAsync();
                await _page.GetByLabel("Amount").FillAsync("100");
                await _page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();

                // --- Options ---
                await _page.GetByRole(AriaRole.Button, new() { Name = "Manage Options" }).ClickAsync();
                await _page.GetByLabel("Option Name").FillAsync("Color");
                await _page.GetByLabel("Value").FillAsync("Red");
                await _page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();

                // --- Stock ---
                await _page.GetByRole(AriaRole.Button, new() { Name = "Manage Stock" }).ClickAsync();
                await _page.GetByLabel("Quantity").FillAsync("50");
                await _page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();

                // --- Activation ---
                await _page.GetByRole(AriaRole.Button, new() { Name = "Activate" }).ClickAsync();

                // --- Delete Variant ---
                await _page.GetByRole(AriaRole.Button, new() { Name = "Delete" }).ClickAsync();
                await _page.GetByRole(AriaRole.Button, new() { Name = "delete" }).ClickAsync();
            }
        }
    }
