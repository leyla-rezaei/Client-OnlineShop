namespace OnlineShop.Shared.Modules.Common
{
    public class FilterModels

    {
        public enum FilterFieldType
        {
            Text,
            Select,
            Bool,
            Date,
            Guid,
            Number
        }

        public class FilterOption
        {
            public string Value { get; set; } = "";
            public string Label { get; set; } = "";

            // سازنده با دو آرگومان
            public FilterOption(string value, string label)
            {
                Value = value;
                Label = label;
            }

            // سازنده پیش‌فرض
            public FilterOption() { }
        }


        public class FilterField
        {
            public string Key { get; set; } = "";
            public string Label { get; set; } = "";
            public FilterFieldType Type { get; set; }
            public string Section { get; set; } = "General";
            public List<FilterOption> Options { get; set; } = new();

            public object? DefaultValue { get; set; }
        }
    }

}

