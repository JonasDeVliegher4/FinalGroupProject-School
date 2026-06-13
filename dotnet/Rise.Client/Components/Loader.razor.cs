using Microsoft.AspNetCore.Components;

namespace Rise.Client.Components
{
    public partial class Loader
    {
        [Parameter] public string Size { get; set; } = "3rem";
        [Parameter] public string BorderWidth { get; set; } = "0.25em";
    }
}