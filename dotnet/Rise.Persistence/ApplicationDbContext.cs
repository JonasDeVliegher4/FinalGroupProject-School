using Microsoft.EntityFrameworkCore;
using Rise.Domain.Giftcard;
using Rise.Domain.Cinemas;
using Rise.Domain.Events;
using Rise.Domain.Shows;
using Rise.Domain.Tickets;
using Rise.Domain.TenAccesPass;
using Rise.Domain.Users;
using Rise.Domain.Genres;

namespace Rise.Persistence;

/// <inheritdoc />
public class ApplicationDbContext : DbContext
{
    public DbSet<Show> Shows => Set<Show>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<Cinema> Cinemas => Set<Cinema>();
    public DbSet<Showing> Showings => Set<Showing>();
    public DbSet<Screen> Screens => Set<Screen>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Wishlist> Wishlists => Set<Wishlist>();
    public DbSet<TenAccesPass> TenAccesPass => Set<TenAccesPass>();
    public DbSet<Giftcard> Giftcards => Set<Giftcard>();

    public ApplicationDbContext(DbContextOptions options) : base(options)
    {

    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // All columns in the database have a maxlength of 4000.
        // in NVARACHAR 4000 is the maximum length that can be indexed by a database.
        // Some columns need more length, but these can be set on the configuration level for that Entity in particular.
        configurationBuilder.Properties<string>().HaveMaxLength(2_000);
        // All decimals columns should have 2 digits after the comma
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Applying all types of IEntityTypeConfiguration in the Persistence project.
        
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

}

