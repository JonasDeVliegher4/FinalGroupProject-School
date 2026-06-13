using FluentAssertions.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Rise.Client.Mock;
using Rise.Client.Pages.MovieDetails.Components;
using Rise.Shared.Cinemas;
using Rise.Shared.Showings;
using Rise.Shared.Shows;
using Rise.Shared.Users;
using Rise.Shared.Wishlist;
using Shouldly;

namespace Rise.Client.Pages.MovieDetails
{
    public class MovieDetailsTests : TestContext
    {
        public MovieDetailsTests()
        {
            // Register mock services
            Services.AddAuthorizationCore();
            Services.AddSingleton<AuthenticationStateProvider, MockAuthenticationStateProvider>();
            Services.AddSingleton<IAuthorizationService, FakeAuthorizationService>();
            Services.AddSingleton<IShowService, MockShowService>();
            Services.AddSingleton<IShowingService, MockShowingService>();
            Services.AddSingleton<ICinemaService, MockCinemaService>();
            Services.AddSingleton<IUserService, MockUserService>();
            Services.AddSingleton<IWishlistService, MockWishlistService>();
        }

        [Fact]
        public void MoviePosterRendersCorrectly()
        {
            // Arrange
            var cut = RenderComponent<CascadingAuthenticationState>(parameters =>
            {
                parameters.AddChildContent<MovieDetails>(childParameters =>
                {
                    childParameters.Add(p => p.showId, 1);
                });
            });
            // Act
            var poster = cut.FindComponent<MoviePoster>();
            // Assert
            poster.ShouldNotBeNull();
        }

        [Fact]
        public void MovieSynopsisRendersCorrectly()
        {
            // Arrange
            var cut = RenderComponent<CascadingAuthenticationState>(parameters =>
            {
                parameters.AddChildContent<MovieDetails>(childParameters =>
                {
                    childParameters.Add(p => p.showId, 1);
                });
            });
            // Act
            var synopsis = cut.FindComponent<MovieSynopsis>();
            // Assert
            synopsis.ShouldNotBeNull();
        }

        [Fact]
        public void MovieInfoRendersCorrectly()
        {
            // Arrange
            var cut = RenderComponent<CascadingAuthenticationState>(parameters =>
            {
                parameters.AddChildContent<MovieDetails>(childParameters =>
                {
                    childParameters.Add(p => p.showId, 1);
                });
            });
            // Act
            var movieInfo = cut.FindComponent<MovieInfo>();
            // Assert
            movieInfo.ShouldNotBeNull();
        }

        [Fact]
        public void ShowingPriceRenderCorrectly()
        {
            // Arrange
            var cut = RenderComponent<CascadingAuthenticationState>(parameters =>
            {
                parameters.AddChildContent<MovieDetails>(childParameters =>
                {
                    childParameters.Add(p => p.showId, 1);
                });
            });
            // Act
            var price = cut.Find("#price").TextContent;
            // Assert
            price.ShouldBe("Prijs: 15,5");
        }

        [Fact]
        public void TimeSlotsRenderCorrectly()
        {
            // Arrange
            var cut = RenderComponent<CascadingAuthenticationState>(parameters =>
            {
                parameters.AddChildContent<MovieDetails>(childParameters =>
                {
                    childParameters.Add(p => p.showId, 1);
                });
            });
            // Act
            var timeslot = cut.FindComponent<Timeslot>();

            // Assert
            timeslot.ShouldNotBeNull();

            // Check the number of options (assuming options are rendered inside the Timeslot)
            var options = timeslot.FindAll("option");
            options.Count.ShouldBeGreaterThan(0);
        }
    }
}
