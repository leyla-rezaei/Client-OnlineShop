using System.ComponentModel.DataAnnotations;
using System.Reflection;
using static OnlineShop.Shared.Modules.Common.FilterModels;

namespace OnlineShop.Shared.Modules.Common
{
    public static class FilterAutoGenerator
    {
        /// <summary>
        /// Generate FilterField list for TDto.
        /// lookups: optional dictionary mapping DTO property name => list of FilterOption (value,label)
        /// </summary>
        public static List<FilterField> Generate<TDto>(
            Dictionary<string, List<FilterOption>>? suppliedLookups = null)
        {
            var fields = new List<FilterField>();
            var props = typeof(TDto).GetProperties();

            foreach (var p in props)
            {
                if (p.GetCustomAttribute<FilterIgnoreAttribute>() != null)
                    continue;

                var underlying = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;

                var field = new FilterField
                {
                    Key = p.Name,
                    Label = p.GetCustomAttribute<FilterLabelAttribute>()?.Label
                             ?? p.GetCustomAttribute<DisplayAttribute>()?.Name
                             ?? SplitCamel(p.Name),
                    Section = p.GetCustomAttribute<FilterSectionAttribute>()?.Section ?? "General",
                    DefaultValue = p.GetCustomAttribute<FilterDefaultAttribute>()?.Value
                };

                // -----------------------------
                // TEXT / STRING
                if (underlying == typeof(string))
                {
                    field.Type = FilterFieldType.Text;

                    // اضافه کردن lookup اگر وجود دارد
                    AddLookupOptionsIfExist(field, p.Name, suppliedLookups, field.DefaultValue?.ToString());
                }
                // -----------------------------
                // BOOL  
                else if (underlying == typeof(bool))
                {
                    field.Type = FilterFieldType.Bool;
                }
                // -----------------------------
                // DATE  
                else if (underlying == typeof(DateTime))
                {
                    field.Type = FilterFieldType.Date;
                }
                // -----------------------------
                // ENUM  
                else if (underlying.IsEnum)
                {
                    field.Type = FilterFieldType.Select;

                    field.Options.Add(new FilterOption { Value = "", Label = "All" });

                    foreach (var e in Enum.GetValues(underlying))
                    {
                        field.Options.Add(new FilterOption
                        {
                            Value = Convert.ToString((int)e) ?? "",
                            Label = e.ToString()!
                        });
                    }
                }
                // -----------------------------
                // GUID (with lookup)
                else if (underlying == typeof(Guid))
                {
                    field.Type = FilterFieldType.Guid;

                    AddLookupOptionsIfExist(field, p.Name, suppliedLookups, field.DefaultValue?.ToString());
                }
                // -----------------------------
                // NUMBER
                else if (underlying == typeof(int) || underlying == typeof(decimal) || underlying == typeof(double))
                {
                    field.Type = FilterFieldType.Number;
                }
                else
                {
                    continue; // not supported
                }

                fields.Add(field);
            }

            return fields;
        }

        private static string SplitCamel(string s) =>
            string.Concat(s.Select((x, i) => (i > 0 && char.IsUpper(x)) ? " " + x : x.ToString()));

        /// <summary>
        /// اضافه کردن گزینه‌های lookup و مقدار پیش‌فرض
        /// </summary>
        private static void AddLookupOptionsIfExist(FilterField field, string propertyName,
            Dictionary<string, List<FilterOption>>? suppliedLookups, string? defaultValue = null)
        {
            if (suppliedLookups != null &&
                suppliedLookups.TryGetValue(propertyName, out var options) &&
                options.Any())
            {
                field.Type = FilterFieldType.Select;

                // اضافه کردن گزینه All
                field.Options.Add(new FilterOption { Value = "", Label = "All" });

                // اضافه کردن گزینه‌های واقعی
                field.Options.AddRange(options);

                // مقدار پیش‌فرض اگر وجود دارد
                if (!string.IsNullOrWhiteSpace(defaultValue))
                {
                    field.DefaultValue = defaultValue;
                }
            }
        }
    }
}

