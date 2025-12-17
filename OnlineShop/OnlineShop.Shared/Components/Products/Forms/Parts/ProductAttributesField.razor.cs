using Microsoft.AspNetCore.Components;
using MudBlazor;
using OnlineShop.Shared.Modules.Common;
using OnlineShop.Shared.Modules.Products.Dto;
using OnlineShop.Shared.Modules.Products.ViewModels;
using OnlineShop.Shared.Services.Common;
using OnlineShop.Shared.Services.Products;
using System.Text.Json;

namespace OnlineShop.Shared.Components.Products.Forms.Parts
{
    public partial class ProductAttributesField
    {
        [Parameter] public List<ProductAttributeViewModel> Attributes { get; set; } = new();
        [Parameter] public List<LanguageOption> Languages { get; set; } = new();
        [Parameter] public string DefaultLanguage { get; set; } = "en-US";
        [Parameter] public Guid? ProductId { get; set; }

        [Inject] private ProductsService ProductsService { get; set; } = default!;
        [Inject] private LanguageSelectionCoordinator LanguageCoordinator { get; set; } = default!;

        private Dictionary<Guid, string> AttrValueMap { get; set; } = new();
        private Dictionary<ProductAttributeViewModel, Guid> _tempIdMap { get; set; } = new();
        private ProductAttributeViewModel? _draggedItem;

        private Guid GetKey(ProductAttributeViewModel attr) => attr.Id ?? _tempIdMap[attr];

        public void LoadAttributes(List<ProductAttributeViewModel> attributes)
        {
            Attributes = attributes;

            foreach (var attr in Attributes)
            {
                // Ensure each attribute has localization for all languages
                foreach (var lang in Languages)
                    _ = attr.GetLocalization(lang.Code);

                // Load current value
                var key = attr.Id ?? Guid.NewGuid();
                if (!AttrValueMap.ContainsKey(key))
                    AttrValueMap[key] = attr.Value.GetString() ?? "";
            }
        }

        private void AddAttribute()
        {
            var tempId = Guid.NewGuid();
            var vm = new ProductAttributeViewModel(LanguageCoordinator)
            {
                Id = tempId,
                Key = "New Feature",
                DataType = "string",
                Value = JsonDocument.Parse("\"\"").RootElement
            };

            //create localization for all languages
            foreach (var lang in Languages)
            _ = vm.GetLocalization(lang.Code);

            Attributes.Add(vm);
            AttrValueMap[tempId] = "";
            _tempIdMap[vm] = tempId;
        }

        private void RemoveAttribute(ProductAttributeViewModel attr)
        {
            Attributes.Remove(attr);
            var key = attr.Id ?? _tempIdMap[attr];
            AttrValueMap.Remove(key);
            _tempIdMap.Remove(attr);
        }

        private Dictionary<string, string> GetField(ProductAttributeViewModel attr, string field)
        {
            return attr.Localizations.ToDictionary(
                kv => kv.Key,
                kv => field switch
                {
                    "DisplayName" => kv.Value.DisplayName ?? "",
                    "UnitDisplayName" => kv.Value.UnitDisplayName ?? "",
                    "Description" => kv.Value.Description ?? "",
                    _ => ""
                });
        }

        private void UpdateField(ProductAttributeViewModel attr, string field, Dictionary<string, string> values)
        {
            foreach (var kv in values)
            {
                attr.SetField(field, kv.Key, kv.Value);
            }
        }

        public UpsertProductAttributesRequest ToRequest()
        {
            var updatedAttributes = Attributes.Select(attr =>
            {
                var key = attr.Id ?? _tempIdMap[attr];
                var strValue = AttrValueMap.TryGetValue(key, out var val) ? val : "";
                var jsonValue = JsonDocument.Parse(System.Text.Json.JsonSerializer.Serialize(strValue)).RootElement;

                return new UpsertProductAttributeItem(
                    attr.Id,
                    attr.Key,
                    attr.DataType,
                    attr.Unit,
                    jsonValue,
                    attr.Localizations.Values.ToList()
                );
            }).ToList();

            return new UpsertProductAttributesRequest { Attributes = updatedAttributes };
        }

        private async Task SaveAttributesAsync()
        {
            if (!ProductId.HasValue) return;

            var request = ToRequest();
            var ok = await ProductsService.UpsertProductAttributesAsync(ProductId.Value, request);

            if (ok)
            {
                for (int i = 0; i < Attributes.Count; i++)
                {
                    var attr = Attributes[i];
                    var key = attr.Id ?? _tempIdMap[attr];
                    if (AttrValueMap.TryGetValue(key, out var val))
                        Attributes[i].Value = JsonDocument.Parse(System.Text.Json.JsonSerializer.Serialize(val)).RootElement;
                }
            }
        }

        private void StartDrag(ProductAttributeViewModel item) => _draggedItem = item;

        private void DropItem(ProductAttributeViewModel target)
        {
            if (_draggedItem == null || target == null) return;

            var fromIndex = Attributes.IndexOf(_draggedItem);
            var toIndex = Attributes.IndexOf(target);
            if (fromIndex < 0 || toIndex < 0) return;

            Attributes.RemoveAt(fromIndex);
            Attributes.Insert(toIndex, _draggedItem);
            _draggedItem = null;
        }
    }
}
