using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Rise.Client.Mock;
using Rise.Shared.Cinemas;
using Rise.Shared.Shows;
using Shouldly;

namespace Rise.Client.Pages.HomePage
{
    public class HomePageTests : TestContext
    {
        public HomePageTests()
        {
            // Register mock services for authorization
            Services.AddAuthorizationCore();
            Services.AddSingleton<AuthenticationStateProvider, MockAuthenticationStateProvider>();
            Services.AddSingleton<IAuthorizationService, MockAuthorizationService>();
            Services.AddSingleton<IShowService, MockShowService>();
            Services.AddSingleton<ICinemaService, MockCinemaService>();
        }

        [Fact]
        public void HomePageRendersCorrectly()
        {
            // Arrange
            var cut = RenderComponent<CascadingAuthenticationState>(parameters =>
            {
                parameters.AddChildContent<HomePage>();
            });

            // Assert
            cut.Find("img#posterRotator");
            cut.Find("h3#showTitel");
            cut.FindAll("select").Count.ShouldBe(2);
            var cinemaDropdown = cut.Find("select#cinema");
            cinemaDropdown.ChildElementCount.ShouldBe(4);
        }

        [Fact]
        public void ClickNextPosterChangesPoster()
        {
            // Arrange
            var cut = RenderComponent<CascadingAuthenticationState>(parameters =>
            {
                parameters.AddChildContent<HomePage>();
            });
            var initialPoster = cut.Find("img#posterRotator").GetAttribute("src");

            // Act
            cut.Find("img#nextPosterBtn").Click();
            var newPoster = cut.Find("img#posterRotator").GetAttribute("src");

            // Assert
            Assert.NotEqual(initialPoster, newPoster);
        }

        [Fact]
        public void ClickPreviousPosterChangesPoster()
        {
            // Arrange
            var cut = RenderComponent<CascadingAuthenticationState>(parameters =>
            {
                parameters.AddChildContent<HomePage>();
            });
            var initialPoster = cut.Find("img#posterRotator").GetAttribute("src");

            // Act
            cut.Find("img#previousPosterBtn").Click();
            var newPoster = cut.Find("img#posterRotator").GetAttribute("src");

            // Assert
            Assert.NotEqual(initialPoster, newPoster);
        }

        [Fact]
        public void ClickNextAndPreviousPosterHasInitialPoster()
        {
            // Arrange
            var cut = RenderComponent<CascadingAuthenticationState>(parameters =>
            {
                parameters.AddChildContent<HomePage>();
            });
            var initialPoster = cut.Find("img#posterRotator").GetAttribute("src");

            // Act
            cut.Find("img#nextPosterBtn").Click();
            var newPoster = cut.Find("img#posterRotator").GetAttribute("src");

            // Assert
            Assert.NotEqual(initialPoster, newPoster);

            // Act
            cut.Find("img#previousPosterBtn").Click();
            var newPoster1 = cut.Find("img#posterRotator").GetAttribute("src");

            // Assert
            Assert.Equal(newPoster1, initialPoster);
        }
    }
}
