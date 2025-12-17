namespace OnlineShop.Shared.Modules.Products.ViewModels
{
    public class EditableAttribute
    {
        public Guid Id { get; set; }
        public string Key { get; set; } = "";
        public string? DataType { get; set; } = "string";
        public string? Unit { get; set; }
        public string? ValueRaw { get; set; } // JSON string
        public List<EditableLocalization> Localizations { get; set; } = new();
    }

    public class EditableLocalization
    {
        public string Culture { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string? UnitDisplayName { get; set; }
        public string? Description { get; set; }
    }

}
