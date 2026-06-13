using Microsoft.AspNetCore.Components;

namespace Rise.Client.Pages.Events.Components
{
    public partial class EventCard
    {
        private bool isExpanded = false;

        [Parameter] public required string Poster { get; set; }
        [Parameter] public required string Title { get; set; }
        [Parameter] public required string Description { get; set; }
        [Parameter] public DateTime Date { get; set; }
        [Parameter] public required string Location { get; set; }
        [Parameter] public double Price { get; set; }

        private void expandInfo()
        {
            isExpanded = !isExpanded;
        }
    }
}