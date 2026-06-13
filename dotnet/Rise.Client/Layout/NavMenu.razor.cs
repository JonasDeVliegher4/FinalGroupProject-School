using Microsoft.AspNetCore.Components;

namespace Rise.Client.Layout
{
    public partial class NavMenu
    {
        [Parameter] public bool IsMenuOpen { get; set; }
        [Parameter] public EventCallback<bool> IsMenuOpenChanged { get; set; }

        private string GetMenuStyle() => IsMenuOpen ? "transform: translateX(0);" : "transform: translateX(100%);";

        private void CloseMenu()
        {
            IsMenuOpenChanged.InvokeAsync(false);
        }
    }
}
