using Microsoft.Playwright;

namespace OnlineShop.E2ETests
{
    public class PartiesE2E : IAsyncLifetime
    {
        private IPlaywright _playwright;
        private IBrowser _browser;
        private IBrowserContext _context;
        private IPage _page;

        private string FrontendUrl = "https://localhost:7272"; // Blazor Frontend
        private string BackendUrl = "https://localhost:7161/api"; // Backend API

        public async Task InitializeAsync()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });

            _context = await _browser.NewContextAsync(new BrowserNewContextOptions
            {
                IgnoreHTTPSErrors = true
            });

            _page = await _context.NewPageAsync();
        }

        public async Task DisposeAsync()
        {
            await _page.CloseAsync();
            await _context.CloseAsync();
            await _browser.CloseAsync();
            _playwright?.Dispose();
        }

        // دریافت زبان‌ها از API
        private async Task<string[]> GetLanguagesAsync()
        {
            var requestContext = await _playwright.APIRequest.NewContextAsync(new()
            {
                BaseURL = BackendUrl,
                IgnoreHTTPSErrors = true
            });

            var response = await requestContext.GetAsync("/settings/languages");
            var json = await response.JsonAsync<List<dynamic>>();
            if (json == null || json.Count == 0) return new[] { "en-US" };
            return json.Select(l => (string)l.id).ToArray();
        }

        // ایجاد داده تستی برای Party
        private dynamic CreatePartyData(string[] languages)
        {
            var ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

            var addresses = new[]
            {
                new Address { City = "Tehran", AddressLine = "Street 123", PostalCode = "12345", CountryCode = "IR" },
                new Address { City = "Mashhad", AddressLine = "Street 456", PostalCode = "67890", CountryCode = "IR" }
            };

            var multiLang = new Dictionary<string, PartyLocalization>();
            foreach (var lang in languages)
            {
                multiLang[lang] = new PartyLocalization
                {
                    DisplayName = $"TestUser-{ts}-{lang}",
                    LegalName = $"LegalCo-{ts}-{lang}",
                    FirstName = "John",
                    LastName = "Doe"
                };
            }

            return new
            {
                Type = "Person",
                Email = $"test{ts}@example.com",
                Phone = "123456789",
                Mobile = "987654321",
                NationalId = $"NID{ts}",
                Active = true,
                Roles = Enum.GetValues<PartyRole>().Cast<PartyRole>().Where(r => r != PartyRole.None).ToArray(),
                Languages = languages,
                MultiLang = multiLang,
                Addresses = addresses
            };
        }

        [Fact]
        public async Task FullPartyCrudAutomaticTest()
        {
            var languages = await GetLanguagesAsync();
            var data = CreatePartyData(languages);

            // --- Go to Parties page ---
            await _page.GotoAsync($"{FrontendUrl}/parties");

            // --- Add Party ---
            await _page.GetByRole(AriaRole.Button, new() { Name = "Add Party" }).ClickAsync();
            await _page.GetByLabel("Party Type").SelectOptionAsync(data.Type);
            await _page.GetByLabel("Email").FillAsync(data.Email);
            await _page.GetByLabel("Phone").FillAsync(data.Phone);
            await _page.GetByLabel("Mobile").FillAsync(data.Mobile);
            await _page.GetByLabel("National ID").FillAsync(data.NationalId);

            // Roles
            foreach (var role in data.Roles)
                await _page.GetByLabel(role.ToString()).SetCheckedAsync(true);

            // Multilingual fields
            foreach (var lang in data.Languages)
            {
                var loc = ((Dictionary<string, PartyLocalization>)data.MultiLang)[lang];
                await _page.GetByLabel($"Display Name ({lang})").FillAsync(loc.DisplayName);
                await _page.GetByLabel($"Legal Name ({lang})").FillAsync(loc.LegalName);
                await _page.GetByLabel($"First Name ({lang})").FillAsync(loc.FirstName);
                await _page.GetByLabel($"Last Name ({lang})").FillAsync(loc.LastName);
            }

            // Addresses
            for (int i = 0; i < data.Addresses.Length; i++)
            {
                var addr = data.Addresses[i];
                if (i > 0)
                    await _page.GetByRole(AriaRole.Button, new() { Name = "Add Address" }).ClickAsync();

                await _page.Locator($"[label='City']").Nth(i).FillAsync(addr.City);
                await _page.Locator($"[label='Address Line']").Nth(i).FillAsync(addr.AddressLine);
                await _page.Locator($"[label='Postal Code']").Nth(i).FillAsync(addr.PostalCode);
                await _page.Locator($"[label='Country']").Nth(i).FillAsync(addr.CountryCode);
            }

            // Save Party
            await _page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();
            await _page.WaitForSelectorAsync($"text={((PartyLocalization)data.MultiLang["en-US"]).DisplayName}");
            Assert.True(await _page.Locator($"text={((PartyLocalization)data.MultiLang["en-US"]).DisplayName}").IsVisibleAsync());

            // --- Edit Party ---
            await _page.Locator($"text={((PartyLocalization)data.MultiLang["en-US"]).DisplayName}")
                .Locator("xpath=..")
                .GetByRole(AriaRole.Button, new() { Name = "Edit" })
                .ClickAsync();

            await _page.GetByLabel("Phone").FillAsync("111222333");

            // حذف آدرس دوم و اضافه کردن آدرس جدید
            await _page.GetByRole(AriaRole.Button, new() { Name = "Delete" }).Nth(1).ClickAsync();
            await _page.GetByRole(AriaRole.Button, new() { Name = "Add Address" }).ClickAsync();
            await _page.Locator($"[label='City']").Nth(1).FillAsync("Isfahan");
            await _page.Locator($"[label='Address Line']").Nth(1).FillAsync("Street 789");
            await _page.Locator($"[label='Postal Code']").Nth(1).FillAsync("54321");
            await _page.Locator($"[label='Country']").Nth(1).FillAsync("IR");

            // ویرایش Display Name چندزبانه
            foreach (var lang in data.Languages)
            {
                var loc = ((Dictionary<string, PartyLocalization>)data.MultiLang)[lang];
                var newName = $"{loc.DisplayName}-Updated";
                await _page.GetByLabel($"Display Name ({lang})").FillAsync(newName);
                loc.DisplayName = newName;
            }

            await _page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();
            await _page.WaitForSelectorAsync($"text={((PartyLocalization)data.MultiLang["en-US"]).DisplayName}");
            Assert.True(await _page.Locator($"text=111222333").IsVisibleAsync());
            Assert.True(await _page.Locator("text=Isfahan").IsVisibleAsync());
            Assert.False(await _page.Locator("text=Mashhad").IsVisibleAsync());

            // --- Delete Party ---
            await _page.Locator($"text={((PartyLocalization)data.MultiLang["en-US"]).DisplayName}")
                .Locator("xpath=..")
                .GetByRole(AriaRole.Button, new() { Name = "Delete" })
                .ClickAsync();

            await _page.GetByRole(AriaRole.Button, new() { Name = "delete" }).ClickAsync(); // Confirm delete
            Assert.False(await _page.Locator($"text={((PartyLocalization)data.MultiLang["en-US"]).DisplayName}").IsVisibleAsync());
        }

        // Helper classes
        public class PartyLocalization
        {
            public string DisplayName { get; set; }
            public string LegalName { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
        }

        public class Address
        {
            public string City { get; set; }
            public string AddressLine { get; set; }
            public string PostalCode { get; set; }
            public string CountryCode { get; set; }
        }

        public enum PartyRole
        {
            None = 0,
            Customer = 1 << 0,
            Supplier = 1 << 1,
            Staff = 1 << 2,
            User = 1 << 3
        }
    }
}
