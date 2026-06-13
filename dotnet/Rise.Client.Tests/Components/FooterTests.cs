using Rise.Client.Layout;
using Rise.Client.Mock;
using Rise.Shared.Cinemas;
using Shouldly;
using System.Linq;

namespace Rise.Client.Components
{
    public class FooterTests : TestContext
    {

        public FooterTests()
        {
            Services.AddSingleton<ICinemaService, MockCinemaService>();
        }

        [Fact]
        public void FooterRendersCorrectly()
        {
            // Arrange: Render the footer component
            var cut = RenderComponent<Footer>();

            // Act: Retrieve elements for assertions
            var cinemaDivs = cut.FindAll("div.flex.flex-col.items-start");
            var programLink = cut.Find("a[href='programmas']");
            var contactLink = cut.Find("a[href='contact']");

            // Assert: Check that cinemas are rendered
            cinemaDivs.Count.ShouldBeGreaterThan(0);

            // Assert: Check specific cinema details
            var mockCinemas = new MockCinemaService().GetAllDetailsAsync().Result; // Use GetAllDetailsAsync
            foreach (var cinema in mockCinemas)
            {
                var cinemaElement = cinemaDivs.FirstOrDefault(div => div.TextContent.Contains(cinema.Name));
                cinemaElement.ShouldNotBeNull();

                cinemaElement.TextContent.ShouldContain(cinema.Name);
                cinemaElement.TextContent.ShouldContain(cinema.Address.Street);
                cinemaElement.TextContent.ShouldContain(cinema.Address.PostalCode);
                cinemaElement.TextContent.ShouldContain(cinema.Address.City);
            }

            // Assert: Check footer links
            programLink.TextContent.ShouldBe("Programma");
            contactLink.TextContent.ShouldBe("Contact");

        }
    }
}
