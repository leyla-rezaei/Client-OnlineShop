using Microsoft.AspNetCore.Components;
using MudBlazor;
using IDialogService = OnlineShop.Shared.Services.IDialogService;

namespace OnlineShop.Web.Services
{
    public class MudDialogService : IDialogService
    {
        private readonly MudBlazor.IDialogService _mudDialogService;

        public MudDialogService(MudBlazor.IDialogService mudDialogService)
        {
            _mudDialogService = mudDialogService;
        }

        public async Task<bool> ShowDialog<TComponent>(string title, Dictionary<string, object>? parameters = null)
            where TComponent : IComponent
        {
            // تبدیل Dictionary به DialogParameters
            var dialogParams = new DialogParameters();
            if (parameters != null)
            {
                foreach (var kv in parameters)
                {
                    dialogParams.Add(kv.Key, kv.Value);
                }
            }

            var options = new DialogOptions
            {
                CloseOnEscapeKey = true,
                MaxWidth = MaxWidth.Small,
                FullWidth = true
            };

            var dialog = _mudDialogService.Show<TComponent>(title, dialogParams, options);
            var result = await dialog.Result;
            return !result.Canceled;
        }
    }
}
