using Microsoft.EntityFrameworkCore;
using Rise.Domain.Exceptions;
using Rise.Domain.Users;
using Rise.Persistence;
using Rise.Shared.TenAccesPass;
using Rise.Shared.Users;

namespace Rise.Services.TenAccesPass
{
    public class TenAccesPassService : ITenAccesPassService
    {
        private readonly ApplicationDbContext dbContext;

        public TenAccesPassService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<TenAccesPassDto>> GetAllTenAccesPassAsync()
        {
            var query = dbContext.TenAccesPass.AsQueryable();
            var TenAccesPass = await query.Select(x => new TenAccesPassDto
            {
                Id = x.Id,
                User = new UserDto.Index
                {
                    Id = x.User.Id,
                    Email = x.User.Email,
                },
                ActivationCode = x.ActivationCode,
                ValueDate = x.ValueDate,
                NumberOfUsesRemaining = x.NumberOfUsesRemaining,
            }).ToListAsync();

            return TenAccesPass;
        }

        public async Task<TenAccesPassDto> GetTenAccesPassAsync(int TenAccesPassId)
        {
            TenAccesPassDto? TenAccesPass = await dbContext.TenAccesPass.Select(x => new TenAccesPassDto
            {
                Id = x.Id,
                User = new UserDto.Index
                {
                    Id = x.User.Id,
                    Email = x.User.Email,
                },
                ValueDate = x.ValueDate,
                ActivationCode = x.ActivationCode,
                NumberOfUsesRemaining = x.NumberOfUsesRemaining,
            }).SingleOrDefaultAsync(x => x.Id == TenAccesPassId);

            if (TenAccesPass is null)
                throw new EntityNotFoundException(nameof(TenAccesPass), TenAccesPassId);

            return TenAccesPass;
        }

        public async Task<IEnumerable<TenAccesPassDto>> GetTenAccesPassesByUserAsync(string userId)
        {

            var query = dbContext.TenAccesPass
            .Include(x => x.User) 
            .Where(x => x.User.AuthId == userId);

        var tenAccesPassList = await query.Select(x => new TenAccesPassDto
        {
            Id = x.Id,
            User = new UserDto.Index
        {
            Id = x.User.Id,
            Email = x.User.Email,
            AuthId=x.User.AuthId
        },
        ActivationCode = x.ActivationCode,
        ValueDate = x.ValueDate,
        NumberOfUsesRemaining = x.NumberOfUsesRemaining,
            }).ToListAsync();

        // Controleer of er resultaten zijn, zo niet, gooi een fout
        if (!tenAccesPassList.Any())
                throw new InvalidOperationException("Geen toegangspassen gevonden voor de gebruiker");

            return tenAccesPassList;

        }

        public async Task<bool> DecreaseNumberOfUsesRemainingAsync(int TenAccesPassId)
        {
            var tenAccesPass = await dbContext.TenAccesPass.FindAsync(TenAccesPassId);

            if (tenAccesPass == null)
                throw new EntityNotFoundException(nameof(TenAccesPass), TenAccesPassId);

            if (tenAccesPass.NumberOfUsesRemaining < 1)
                throw new InvalidOperationException("Aantal resterende beurten is niet voldoende.");

            tenAccesPass.NumberOfUsesRemaining -= 1;
            await dbContext.SaveChangesAsync();

            return true;
        }
    }
}
