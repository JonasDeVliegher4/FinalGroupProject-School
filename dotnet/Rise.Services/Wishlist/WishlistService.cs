using Microsoft.EntityFrameworkCore;
using Rise.Domain.Exceptions;
using Rise.Persistence;
using Rise.Shared.Shows;
using Rise.Shared.Users;
using Rise.Shared.Wishlist;
using Rise.Shared.Genres;

namespace Rise.Services.Wishlist
{
   public class WishlistService : IWishlistService
{
    private readonly ApplicationDbContext dbContext;

    public WishlistService(ApplicationDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IEnumerable<WishlistDto>> GetAllWishlistsAsync()
    {
        var query = dbContext.Wishlists
            .OrderByDescending(x => x.Id);

        var wishlists = await query.Select(x => new WishlistDto
        {
            Id = x.Id,
            User = x.User != null ? new UserDto.Index
            {
                Id = x.User.Id,
                Email = x.User.Email ?? "No email provided",
                AuthId = x.User.AuthId != null ? x.User.AuthId : "No AuthId provided"
            } : null,
            Show = x.Show != null ? new ShowDto.Index
            {
                Id = x.Show.Id,
                Titel = x.Show.Title ?? "No title available",
                Genre = x.Show.Genre != null ? new GenreDto { Description = x.Show.Genre.Description } : new GenreDto { Description = "Unknown genre" },
                Poster = x.Show.Poster ?? "img/default-poster.webp",
                Synopsis = x.Show.Synopsis ?? "No synopsis available",
                ShowShot = x.Show.ShowShot ?? "img/default-shot.webp"
            } : null
        }).ToListAsync();

        return wishlists;
    }

    public async Task<WishlistDto> GetWishlistAsync(int wishlistId)
    {
        WishlistDto? wishlist = await dbContext.Wishlists
            .OrderByDescending(x => x.Id)
            .Select(x => new WishlistDto
            {
                Id = x.Id,
                User = x.User != null ? new UserDto.Index
                {
                    Id = x.User.Id,
                    Email = x.User.Email ?? "No email provided"
                } : null,
                Show = x.Show != null ? new ShowDto.Index
                {
                    Id = x.Show.Id,
                    Titel = x.Show.Title ?? "No title available",
                    Genre = x.Show.Genre != null ? new GenreDto { Description = x.Show.Genre.Description } : new GenreDto { Description = "Unknown genre" },
                    Poster = x.Show.Poster ?? "img/default-poster.webp",
                    Synopsis = x.Show.Synopsis ?? "No synopsis available",
                    ShowShot = x.Show.ShowShot ?? "img/default-shot.webp"
                } : null
            })
            .SingleOrDefaultAsync(x => x.Id == wishlistId);

        if (wishlist is null)
            throw new EntityNotFoundException(nameof(Wishlist), wishlistId);

        return wishlist;
    }

    public async Task AddWishlistItem(int userId, int showId)
    {
        bool existingItem = await dbContext.Wishlists.AnyAsync(w => w.User.Id == userId && w.Show.Id == showId);

        if (existingItem)
        {
            throw new InvalidOperationException("Film is reeds al in wishlist toegevoegd");
        }

        var user = await dbContext.Users.FindAsync(userId);
        if (user is null)
            throw new EntityNotFoundException(nameof(user), userId);
        var show = await dbContext.Shows.FindAsync(showId);
        if (user is null)
            throw new EntityNotFoundException(nameof(show), showId);

        var wishlistItem = new Domain.Users.Wishlist(user, show);

        dbContext.Wishlists.Add(wishlistItem);
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteById(int wishlistId)
    {
        var wishlistToDelete = await dbContext.Wishlists.FindAsync(wishlistId);
        if (wishlistToDelete is null)
            throw new EntityNotFoundException(nameof(wishlistToDelete), wishlistId);

        dbContext.Wishlists.Remove(wishlistToDelete);
        await dbContext.SaveChangesAsync();
    }


    public async Task<IEnumerable<WishlistDto>> GetWishlistByAuthIdAsync(string authId)
{
    var user = await dbContext.Users
        .Where(u => u.AuthId == authId)
        .Select(u => new { u.Id })
        .SingleOrDefaultAsync();

    if (user == null)
        throw new EntityNotFoundException(nameof(user), authId);

    var wishlists = await dbContext.Wishlists
        .Where(w => w.User.Id == user.Id)
        .OrderByDescending(w => w.Id)
        .Select(w => new WishlistDto
        {
            Id = w.Id,
            User = new UserDto.Index
            {
                Id = w.User.Id,
                Email = w.User.Email,
                AuthId = w.User.AuthId
            },
            Show = new ShowDto.Index
            {
                Id = w.Show.Id,
                Titel = w.Show.Title,
                Genre = w.Show.Genre != null
                    ? new GenreDto { Description = w.Show.Genre.Description }
                    : new GenreDto { Description = "Unknown genre" },
                Poster = w.Show.Poster,
                Synopsis = w.Show.Synopsis,
                ShowShot = w.Show.ShowShot
            }
        })
        .ToListAsync();

    return wishlists;
}

}

}
