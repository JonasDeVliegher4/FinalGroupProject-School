using Microsoft.EntityFrameworkCore;
using Rise.Domain.Exceptions;
using Rise.Persistence;
using Rise.Shared.Giftcards;
using Rise.Shared.Users;

namespace Rise.Services.Giftcardnen
{
    public class GiftcardService : IGiftcardService
    {
        private readonly ApplicationDbContext dbContext;

        public GiftcardService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<GiftcardDto>> GetAllGiftcardsAsync()
        {
            var query = dbContext.Giftcards.AsQueryable();
            var giftcards = await query.Select(x => new GiftcardDto
            {
                Id = x.Id,
                User = new UserDto.Index
                {
                    Id = x.User.Id,
                    Email = x.User.Email,
                    AuthId = x.User.AuthId,
                },
                ValueDate = x.ValueDate,
                IsUsed = x.IsUsed,
            }).ToListAsync();

            return giftcards;
        }

        public async Task<GiftcardDto> GetGiftcardAsync(int giftcardId)
        {
            GiftcardDto? giftcard = await dbContext.Giftcards.Select(x => new GiftcardDto
            {
                Id = x.Id,
                User = new UserDto.Index
                {
                    Id = x.User.Id,
                    Email = x.User.Email,
                },
                ValueDate = x.ValueDate,
                IsUsed = x.IsUsed,
            }).SingleOrDefaultAsync(x => x.Id == giftcardId);

            if (giftcard is null)
                throw new EntityNotFoundException(nameof(GiftcardDto), giftcardId);

            return giftcard;
        }

        public async Task<IEnumerable<GiftcardDto>> GetGiftcardsByAuthIdAsync(string authId)
        {
            var user = await dbContext.Users
                .Where(u => u.AuthId == authId)
                .Select(u => new { u.Id })
                .SingleOrDefaultAsync();

            if (user == null)
                throw new EntityNotFoundException(nameof(user), authId);

            var giftcards = await dbContext.Giftcards
                .Where(g => g.User.Id == user.Id)
                .Select(g => new GiftcardDto
                {
                    Id = g.Id,
                    User = new UserDto.Index
                    {
                        Id = g.User.Id,
                        Email = g.User.Email,
                        AuthId = g.User.AuthId
                    },
                    ValueDate = g.ValueDate,
                    IsUsed = g.IsUsed
                })
                .ToListAsync();

            return giftcards;
        }
    }
}
