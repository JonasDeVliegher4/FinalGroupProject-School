using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.Contact.Components
{
    public partial class FactuurInfo
    {
        [Parameter]
        public string Title { get; set; } = string.Empty;

        [Parameter]
        public string RekeneingNummer { get; set; } = string.Empty;
    }
}
