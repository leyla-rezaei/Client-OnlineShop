using Microsoft.AspNetCore.Components;

namespace OnlineShop.Shared.Components.Parties
{
    public partial class PartyStatusToggle
    {
        [Parameter] public bool IsActive { get; set; }
        [Parameter] public EventCallback<bool> OnToggle { get; set; }

        private string Label => IsActive ? "Active" : "Inactive";

        private async Task OnToggledChanged(ChangeEventArgs args)
        {
            if (args.Value is bool newValue)
            {
                IsActive = newValue;
                await OnToggle.InvokeAsync(IsActive);
            }
        }
    }
}
