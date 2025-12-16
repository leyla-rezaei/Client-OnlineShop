using MudBlazor;
using OnlineShop.Shared.Components.Common;
using OnlineShop.Shared.Modules.Common;
using System.Reflection;

using static OnlineShop.Shared.Modules.Common.FilterModels;
namespace OnlineShop.Shared.Services.Common

{
        public class FilterService : IFilterService
        {
            private readonly IDialogService _dialog;
            private readonly IServiceProvider _provider;

            public FilterService(IDialogService dialog, IServiceProvider provider)
            {
                _dialog = dialog;
                _provider = provider;
            }

            public async Task<TResult?> OpenFilterDialogAsync<TDto, TResult>(
                Dictionary<string, List<FilterOption>>? lookups = null,
                string? title = null)
                where TResult : class, new()
            {
                // 1. Resolve internal lookups using attributes
                lookups ??= await ResolveLookupProviders<TDto>();

                // 2. Auto-generate form
                var fields = FilterAutoGenerator.Generate<TDto>(lookups);

                var parameters = new DialogParameters
                {
                    ["Fields"] = fields
                };

                var dialog = await _dialog.ShowAsync<GenericFilterDialog>(
                    title ?? "Filter",
                    parameters,
                    new DialogOptions { FullWidth = true, MaxWidth = MaxWidth.Medium });

                var result = await dialog.Result;
                if (result.Canceled || result.Data is not Dictionary<string, object?> dict)
                    return null;

                // 3. Convert dict → output DTO (TResult)
                return ConvertDictionaryToDto<TResult>(dict);
            }

        private async Task<Dictionary<string, List<FilterOption>>> ResolveLookupProviders<TDto>()
        {
            var dict = new Dictionary<string, List<FilterOption>>();

            foreach (var p in typeof(TDto).GetProperties())
            {
                var attr = p.GetCustomAttribute<FilterLookupAttribute>();
                if (attr == null) continue;

                var provider = _provider.GetService(attr.ProviderType);

                if (provider == null) continue;

                if (provider is IFilterLookupProvider lookupProvider)
                {
                    var items = await lookupProvider.GetOptionsAsync();
                    dict[p.Name] = items;
                }

            }

            return dict;
        }

        private static TResult ConvertDictionaryToDto<TResult>(Dictionary<string, object?> values)
                where TResult : class, new()
            {
                var dto = new TResult();
                var props = typeof(TResult).GetProperties();

                foreach (var p in props)
                {
                    if (values.TryGetValue(p.Name, out var val))
                    {
                        if (val == null)
                        {
                            p.SetValue(dto, null);
                            continue;
                        }

                        var type = Nullable.GetUnderlyingType(p.PropertyType) ?? p.PropertyType;

                        try
                        {
                            object? converted = Convert.ChangeType(val, type);
                            p.SetValue(dto, converted);
                        }
                        catch
                        {
                            // ignore errors silently
                        }
                    }
                }

                return dto;
            }
        }
    }

