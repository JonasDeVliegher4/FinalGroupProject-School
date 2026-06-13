using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.Contact.Components
{
    public partial class ZalenInfo
    {
        [Parameter]
        public string Text { get; set; } = string.Empty;

        [Parameter]
        public List<string> zalen { get; set; } = [];
    }
}
