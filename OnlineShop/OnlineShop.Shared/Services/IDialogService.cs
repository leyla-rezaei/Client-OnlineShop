using Microsoft.AspNetCore.Components;

namespace OnlineShop.Shared.Services
{
    public interface IDialogService
    {
        /// <summary>
        /// باز کردن دیالوگ با یک کامپوننت Blazor
        /// </summary>
        /// <typeparam name="TComponent">نوع کامپوننت</typeparam>
        /// <param name="title">عنوان دیالوگ</param>
        /// <param name="parameters">پارامترهای ورودی برای کامپوننت</param>
        /// <returns>True اگر کاربر OK زده باشد، False در غیر این صورت</returns>
        Task<bool> ShowDialog<TComponent>(string title, Dictionary<string, object>? parameters = null) where TComponent : IComponent;
    }
}
