using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Rise.Shared.Events;

namespace Rise.Client.Pages.Events
{
    public partial class EventPage
    {
        private IEnumerable<EventDto.Index> Events;
        private bool IsLoading { get; set; } = true;
        [Inject] public IEventService EventService { get; set; }
        protected override async Task OnInitializedAsync()
        {
            await GetEventsAsync();
        }

        private async Task GetEventsAsync()
        {
            try
            {
                IsLoading = true;
                Events = await EventService.GetIndexAsync();
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}