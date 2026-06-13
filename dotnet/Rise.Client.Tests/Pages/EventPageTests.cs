using Rise.Client.Pages.Events.Components;
using Rise.Client.Pages.Events;
using Shouldly;
using System.Linq;
using System;
using Rise.Shared.Events;
using Rise.Client.Mock;

namespace Rise.Client.Pages
{
    public class EventPageTest : TestContext
    {

        public EventPageTest()
        {
            Services.AddSingleton<IEventService, MockEventService>();
        }
        
        [Fact]
        public void EventPageRenders_FutureEventsOnly()
        {

            // Arrange
            var cut = RenderComponent<EventPage>();
            // Act
            var eventCards = cut.FindComponents<EventCard>();
            // Assert
            eventCards.ShouldNotBeEmpty();
            foreach (var eventCard in eventCards)
            {
                var eventDate = eventCard.Instance.Date;
                eventDate.ShouldBeGreaterThan(DateTime.Now, "EventPage should only show future events.");
            }
        }

        [Fact]
        public void EventPageRenders_EventsOrderedByDate()
        {

            // Arrange
            var cut = RenderComponent<EventPage>();
            // Act
            var eventDates = cut.FindComponents<EventCard>()
                                .Select(eventCard => eventCard.Instance.Date)
                                .ToList();
            // Assert
            eventDates.ShouldBe(eventDates.OrderBy(date => date));
        }

        [Fact]
        public void EventCardDisplaysCorrectEventDetails()
        {
            // Arrange: Set up a sample event
            var sampleEvent = new
            {
                Poster = "sample.jpg",
                Title = "Sample Event",
                Description = "Sample Description",
                Date = DateTime.Now.AddDays(10),
                Location = "Sample Location",
                Price = 15.99
            };

            // Render a single EventCard with the sample event data
            var cut = RenderComponent<EventCard>(parameters => parameters
                .Add(p => p.Poster, sampleEvent.Poster)
                .Add(p => p.Title, sampleEvent.Title)
                .Add(p => p.Description, sampleEvent.Description)
                .Add(p => p.Date, sampleEvent.Date)
                .Add(p => p.Location, sampleEvent.Location)
                .Add(p => p.Price, sampleEvent.Price)
            );

            // Act & Assert: Verify each detail in the rendered output
            cut.Find("img").GetAttribute("src").ShouldBe(sampleEvent.Poster);
            cut.Find("h3").TextContent.ShouldBe(sampleEvent.Title);

            // Retrieve all elements with the 'text-gray-700' class
            var textElements = cut.FindAll(".text-gray-700");

            // Check that each relevant piece of information is present
            textElements[0].TextContent.ShouldContain(sampleEvent.Date.ToString("dd-MM-yyyy"));
            textElements[1].TextContent.ShouldContain(sampleEvent.Location);
            textElements[2].TextContent.ShouldContain($"€ {sampleEvent.Price}");
        }

        [Fact]
        public void EventCardTogglesDescriptionVisibilityOnClick()
        {
            // Arrange: Set up a sample event
            var sampleEvent = new
            {
                Poster = "sample.jpg",
                Title = "Sample Event",
                Description = "Sample Description",
                Date = DateTime.Now.AddDays(10),
                Location = "Sample Location",
                Price = 15.99
            };

            // Render the EventCard component
            var cut = RenderComponent<EventCard>(parameters => parameters
                .Add(p => p.Poster, sampleEvent.Poster)
                .Add(p => p.Title, sampleEvent.Title)
                .Add(p => p.Description, sampleEvent.Description)
                .Add(p => p.Date, sampleEvent.Date)
                .Add(p => p.Location, sampleEvent.Location)
                .Add(p => p.Price, sampleEvent.Price)
            );

            // Act & Assert: Verify that description is initially hidden
            cut.FindAll("p").Any(p => p.TextContent.Contains(sampleEvent.Description)).ShouldBeFalse();

            // Click the expand button to toggle the description visibility
            var expandButton = cut.Find("button");
            expandButton.Click();

            // Verify that the description is now visible
            cut.FindAll("p").Any(p => p.TextContent.Contains(sampleEvent.Description)).ShouldBeTrue();

            // Click the expand button again to hide the description
            expandButton.Click();

            // Verify that the description is hidden again
            cut.FindAll("p").Any(p => p.TextContent.Contains(sampleEvent.Description)).ShouldBeFalse();
        }
    }
}
