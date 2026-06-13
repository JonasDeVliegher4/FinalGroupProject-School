using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Rise.Client.Mock;
using Rise.Shared.Cinemas;
using Rise.Shared.Events;
using Rise.Shared.Showings;
using Rise.Shared.Shows;
using Rise.Shared.Users;
using Rise.Shared.Wishlist;

public static class MockServiceSetup
{
    public static void AddMockServices(IServiceCollection services)
    {
        services.AddAuthorizationCore();
        services.AddSingleton<IAuthorizationPolicyProvider, DefaultAuthorizationPolicyProvider>();
        services.AddSingleton<AuthenticationStateProvider, MockAuthenticationStateProvider>();
        services.AddSingleton<IEventService, MockEventService>();
        services.AddSingleton<IShowService, MockShowService>();
        services.AddSingleton<ICinemaService, MockCinemaService>();
        services.AddSingleton<IShowingService, MockShowingService>();
        services.AddSingleton<IUserService, MockUserService>();
        services.AddSingleton<IWishlistService, MockWishlistService>();
    }
}
