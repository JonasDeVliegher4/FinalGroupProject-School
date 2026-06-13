using Microsoft.AspNetCore.Components;

namespace Rise.Client.Components.Icons
{
    public partial class BannerButton
    {
        [Parameter] public EventCallback OnClick { get; set; }
        [Parameter] public RenderFragment? ChildContent { get; set; }

        [Parameter(CaptureUnmatchedValues = true)]
        public Dictionary<string, object>? AdditionalAttributes { get; set; }
        [Parameter] public string AltText { get; set; } = "Arrow";                  


    }
}