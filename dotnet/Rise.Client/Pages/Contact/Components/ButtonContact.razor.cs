using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.Contact.Components
{
	public partial class ButtonContact
	{
		[Parameter]
		public string CssClass { get; set; } = "";

		[Parameter]
		public EventCallback OnClick { get; set; }  // Callback voor de klikgebeurtenis

        [Parameter] 
		public RenderFragment? ChildContent { get; set; }

        [Parameter]
		public string id { get; set; } = "";

	}
}
