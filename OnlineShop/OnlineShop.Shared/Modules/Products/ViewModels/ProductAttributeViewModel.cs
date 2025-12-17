using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.Dto;
using OnlineShop.Shared.Services.Common;
using OnlineShop.Shared.Services.Products;
using System.Text.Json;

namespace OnlineShop.Shared.Modules.Products.ViewModels
{

    // ViewModel برای Attribute که از LocalizableViewModelBase ارث‌بری می‌کند
    public class ProductAttributeViewModel : LocalizableViewModelBase<UpsertProductAttributeLocalizationItem>
    {
        public Guid? Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string DataType { get; set; } = "string";
        public string? Unit { get; set; }
        public JsonElement Value { get; set; }

        public ProductAttributeViewModel(LanguageSelectionCoordinator coordinator) : base(coordinator) { }
        public void SetField(string field, string language, string value)
        {
            var loc = GetLocalization(language);
            loc = field switch
            {
                "DisplayName" => loc with { DisplayName = value },
                "UnitDisplayName" => loc with { UnitDisplayName = value },
                "Description" => loc with { Description = value },
                _ => loc
            };
            SetLocalization(language, loc);
        }

        protected override UpsertProductAttributeLocalizationItem CreateEmptyLocalization(string language)
        {
            return new UpsertProductAttributeLocalizationItem(
                Culture: language,
                DisplayName: "",
                UnitDisplayName: "",
                Description: ""
            );
        }
    }

}
