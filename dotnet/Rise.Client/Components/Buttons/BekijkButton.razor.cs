using Microsoft.AspNetCore.Components;
using Serilog;

namespace Rise.Client.Components.Buttons
{
    public partial class BekijkButton
    {
        [Parameter] public EventCallback OnClick { get; set; }
        [Parameter] public RenderFragment? ChildContent { get; set; }

        [Parameter(CaptureUnmatchedValues = true)]
        public Dictionary<string, object>? AdditionalAttributes { get; set; }

        [Inject] private NavigationManager NavigationManager { get; set; } = default!;

        private async Task HandleClick()
        {
            Log.Information("BekijkButton clicked!");
            if (OnClick.HasDelegate)
            {
                await OnClick.InvokeAsync();
            }
        }
    }
}
