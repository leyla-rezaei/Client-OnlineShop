using Microsoft.AspNetCore.Components;
using MudBlazor;
using static OnlineShop.Shared.Modules.Common.FilterModels;

namespace OnlineShop.Shared.Components.Common
{
    public partial class GenericFilterDialog
    {

        [Parameter] public List<FilterField> Fields { get; set; } = new();
        [CascadingParameter] public IMudDialogInstance MudDialog { get; set; } = default!;

        private Dictionary<string, string?> values = new();
        private Dictionary<string, bool?> boolValues = new();
        private Dictionary<string, DateTime?> dateValues = new();

        protected override void OnInitialized()
        {
            base.OnInitialized();
            foreach (var f in Fields)
            {
                // مقدار پیش‌فرض را به string? تبدیل می‌کنیم
                values[f.Key] = f.DefaultValue as string;

                if (f.Type == FilterFieldType.Bool)
                {
                    boolValues[f.Key] = f.DefaultValue is bool b ? b : null;
                }

                if (f.Type == FilterFieldType.Date)
                {
                    dateValues[f.Key] = f.DefaultValue as DateTime?;
                }
            }
        }

        private void Cancel() => MudDialog.Cancel();

        private void Apply()
        {
            var result = new Dictionary<string, object?>();
            foreach (var f in Fields)
            {
                if (f.Type == FilterFieldType.Bool)
                    result[f.Key] = boolValues.TryGetValue(f.Key, out var bv) ? bv : null;
                else if (f.Type == FilterFieldType.Date)
                    result[f.Key] = dateValues.TryGetValue(f.Key, out var dv) ? dv : null;
                else
                    result[f.Key] = values.TryGetValue(f.Key, out var sv) ? sv : null;
            }

            MudDialog.Close(DialogResult.Ok(result));
        }
    }

}
