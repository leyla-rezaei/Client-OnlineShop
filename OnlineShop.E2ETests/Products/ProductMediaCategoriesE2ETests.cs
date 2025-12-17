using Microsoft.Playwright;

namespace OnlineShop.E2ETests.Products
{
    public class ProductMediaCategoriesE2E : IAsyncLifetime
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

            // ارسال payload با DataObject
            var res = await reqCtx.PostAsync("/products", new()
            {
                DataObject = new { code = $"P-{ts}", status = 0 }
            });

            var product = await res.JsonAsync<dynamic>();
            return Guid.Parse(product.id.ToString());
        }

        [Fact]
        public async Task FullMediaCategoriesTest()
        {
            var productId = await CreateTestProductAsync();

            // --- Media CRUD ---
            await _page.GotoAsync($"{FrontendUrl}/products");

            // Add media
            await _page.GetByRole(AriaRole.Button, new() { Name = "Manage Media" }).ClickAsync();
            await _page.GetByRole(AriaRole.Button, new() { Name = "Add Media" }).ClickAsync();
            await _page.Locator("input[type=file]").SetInputFilesAsync("test-image.png");
            await _page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();

            // Reorder media (simulate drag & drop)
            // NOTE: Playwright drag&drop example:
            // await _page.Locator("selector-for-media1").DragToAsync(_page.Locator("selector-for-media2"));

            // Remove media
            await _page.GetByRole(AriaRole.Button, new() { Name = "Delete" }).ClickAsync();

            // --- Categories ---
            await _page.GetByRole(AriaRole.Button, new() { Name = "Manage Categories" }).ClickAsync();
            await _page.GetByLabel("Select Categories").SelectOptionAsync(new[] { "Category1", "Category2" });
            await _page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();

            // API check
            var reqCtx = await _playwright.APIRequest.NewContextAsync(new() { BaseURL = BackendUrl, IgnoreHTTPSErrors = true });
            var mediaListRes = await reqCtx.GetAsync($"/products/{productId}/media");
            var mediaList = await mediaListRes.JsonAsync<List<dynamic>>();
            Assert.Empty(mediaList); // deleted all

            var categoryRes = await reqCtx.GetAsync($"/products/{productId}");
            var productDetail = await categoryRes.JsonAsync<dynamic>();
            Assert.NotEmpty(productDetail.categories);
        }
    }
}
