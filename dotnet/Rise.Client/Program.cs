using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Web;
using Rise.Client;
using Rise.Shared.Shows;
using Rise.Shared.Events;
using Rise.Shared.Cinemas;
using Rise.Shared.Showings;
using Rise.Shared.Tickets; 
using Rise.Shared.Wishlist;
using Rise.Client.Auth;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Serilog;
using Rise.Client.Pages.Events;
using Rise.Client.Pages.Cinemas;
using Rise.Client.Pages.Showings;
using Rise.Client.Pages.TicketOverview;
using Rise.Shared.Users;
using Rise.Client.Pages.Profile;
using Rise.Client.Pages;
using Rise.Shared.TenAccesPass;
using Blazored.Toast;
using Rise.Shared.Giftcards;
using Rise.Client.Pages.Giftcards;
using Rise.Shared.UsersRegistration;
using Rise.Client.Pages.Registration;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddHttpClient<IShowService, ShowService>(client =>
{
    client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}");
});

builder.Services.AddHttpClient<IEventService, EventService>(client =>
{
    client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}");
});

builder.Services.AddHttpClient<ICinemaService, CinemaService>(client =>
{
    client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}");
});

builder.Services.AddHttpClient<IShowingService, ShowingService>(client =>
{
    client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}");
});

builder.Services.AddHttpClient<ITicketService, TicketService>(client =>
{
    client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}");
}).AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();;

builder.Services.AddHttpClient<IWishlistService, WishlistService>(client =>
{
    client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}");
}).AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();;

builder.Services.AddHttpClient<IGiftcardService , GiftcardService>(client =>
{
    client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}");
}).AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();;

builder.Services.AddHttpClient<ITenAccesPassService, TenAccesPassService>(client =>
{
    client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}");
});

builder.Services.AddHttpClient<IRegistrationService, RegistrationService>(client =>
{
    client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}");
});

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.BrowserConsole()
    .CreateLogger();

Log.Information("Serilog logging is successfully initialized!");

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddOidcAuthentication(options =>
{
    builder.Configuration.Bind("Auth0", options.ProviderOptions);
    options.ProviderOptions.ResponseType = "code";
    options.ProviderOptions.PostLogoutRedirectUri = builder.HostEnvironment.BaseAddress;
    options.ProviderOptions.AdditionalProviderParameters.Add("audience", builder.Configuration["Auth0:Audience"]!);
}).AddAccountClaimsPrincipalFactory<ArrayClaimsPrincipalFactory<RemoteUserAccount>>();
builder.Services.AddBlazoredToast();

// Register services with HttpClient and API routes
builder.Services.AddHttpClient<IUserService, UserService>(client =>
{
    client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress);
}).AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();
builder.Services.AddHttpClient<ITenAccesPassService, TenAccesPassService>(client =>
{
    client.BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}");
}).AddHttpMessageHandler<BaseAddressAuthorizationMessageHandler>();

await builder.Build().RunAsync();

Log.CloseAndFlush();
