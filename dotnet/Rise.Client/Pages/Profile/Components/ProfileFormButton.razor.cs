using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.Profile.Components
{
    partial class ProfileFormButton
    {
        [Parameter] public EventCallback OnClick { get; set; }
        [Parameter] public RenderFragment? ChildContent { get; set; }

        [Parameter(CaptureUnmatchedValues = true)]
        public Dictionary<string, object>? AdditionalAttributes { get; set; }
    }
}
