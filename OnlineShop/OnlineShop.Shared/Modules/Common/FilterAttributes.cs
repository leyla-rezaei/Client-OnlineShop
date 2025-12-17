namespace OnlineShop.Shared.Modules.Common
{
    [AttributeUsage(AttributeTargets.Property)]
    public class FilterIgnoreAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Property)]
    public class FilterLabelAttribute : Attribute
    {
        public string Label { get; }
        public FilterLabelAttribute(string label) => Label = label;
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class FilterSectionAttribute : Attribute
    {
        public string Section { get; }
        public FilterSectionAttribute(string section) => Section = section;
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class FilterLookupAttribute : Attribute
    {
        public Type ProviderType { get; }

        public FilterLookupAttribute(Type providerType) => ProviderType = providerType;
    }
    //[AttributeUsage(AttributeTargets.Property)]
    //public class FilterLookupAttribute : Attribute
    //{
    //    public string ProviderName { get; }
    //    public FilterLookupAttribute(string providerName) => ProviderName = providerName;
    //}

    [AttributeUsage(AttributeTargets.Property)]
    public class FilterDefaultAttribute : Attribute
    {
        public object? Value { get; }
        public FilterDefaultAttribute(object? value) => Value = value;
    }
}

