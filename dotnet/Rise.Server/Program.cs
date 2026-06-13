using Microsoft.EntityFrameworkCore;
using Rise.Persistence;
using Rise.Persistence.Triggers;
using Rise.Services.Shows;
using Rise.Shared.Shows;
using Rise.Shared.Genres;
using Rise.Shared.Events;
using Rise.Shared.Cinemas;
using System.Security.Claims;
using Auth0Net.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Rise.Server.Auth;
using Rise.Services.Auth;
using Rise.Services.Events;
using Rise.Services.Cinemas;
using Rise.Services.Showings;
using Rise.Services.Users;
using Rise.Services.Tickets;
using Rise.Services.Wishlist;
using Rise.Shared.Showings;
using Rise.Shared.Users;
using Rise.Shared.Tickets;
using Serilog;
using Rise.Shared.Wishlist;
using Rise.Services.TenAccesPass;
using Rise.Shared.TenAccesPass;
using Rise.Shared.Giftcards;
using Rise.Services.Giftcardnen;
using Rise.Services;
using Rise.Shared.UsersRegistration;
using Rise.Services.UsersRegistration;
using Rise.Shared.UsersRegistration;
using Auth0.ManagementApi;


var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddLogging();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.CustomSchemaIds(type => type.DeclaringType is null ? $"{type.Name}" : $"{type.DeclaringType?.Name}.{type.Name}");
    options.EnableAnnotations();
});

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.Authority = builder.Configuration["Auth0:Authority"];
    options.Audience = builder.Configuration["Auth0:ApiIdentifier"];
    options.TokenValidationParameters = new TokenValidationParameters
    {
        RoleClaimType = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role", // Custom role claim
        NameClaimType = ClaimTypes.NameIdentifier
    };
});

// Auth0 Management Client setup
builder.Services.AddAuth0AuthenticationClient(config =>
{
    config.Domain = builder.Configuration["Auth0:Authority"]!;
    config.ClientId = builder.Configuration["Auth0:M2MClientId"];
    config.ClientSecret = builder.Configuration["Auth0:M2MClientSecret"];
});

builder.Services.AddAuth0ManagementClient().AddManagementAccessToken();

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SqlServer"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure();
            sqlOptions.CommandTimeout(300);
        }       
    );
    options.EnableDetailedErrors();
    options.EnableSensitiveDataLogging();
    options.UseTriggers(options => options.AddTrigger<EntityBeforeSaveTrigger>());
});

builder.Services.AddScoped<IShowService, ShowService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<ICinemaService, CinemaService>();
builder.Services.AddScoped<IShowingService, ShowingService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITicketService, TicketService>();
builder.Services.AddScoped<IWishlistService, WishlistService>();
builder.Services.AddScoped<ITenAccesPassService, TenAccesPassService>();
builder.Services.AddScoped<IGiftcardService, GiftcardService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();

// builder.Services.AddSingleton<IManagementApiClient, ManagementApiClient>();
// builder.Services.AddScoped<IAuthContextProvider, HttpContextAuthProvider>();


// Configure HTTP context and authentication provider
builder.Services.AddHttpContextAccessor()
                .AddScoped<IAuthContextProvider, HttpContextAuthProvider>();
builder.Services.AddScoped<ITenAccesPassService, TenAccesPassService>();


var app = builder.Build();

// Apply migrations and seed data
using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.Migrate(); // Automatically apply migrations

        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Seeder>>();
        Seeder seeder = new Seeder(dbContext, logger);
        await seeder.SeedAsync(); // Seed initial data
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        throw; // Re-throw the exception to terminate the application if necessary
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers().RequireAuthorization();
app.MapFallbackToFile("index.html");

app.Run();
