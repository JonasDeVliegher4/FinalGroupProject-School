using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.Contact.Components
{
    public partial class OpeningsurenInfo
    {
        [Parameter]
        public string EerstText { get; set; } = string.Empty;

        [Parameter]
        public List<string> Uren { get; set; } = [];

        [Parameter]
        public string ExtraText { get; set; } = string.Empty;
    }
}
