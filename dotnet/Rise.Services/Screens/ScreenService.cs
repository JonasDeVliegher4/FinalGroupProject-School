using Microsoft.EntityFrameworkCore;
using Rise.Domain.Exceptions;
using Rise.Persistence;
using Rise.Shared.Cinemas;
using Rise.Shared.Screens;

namespace Rise.Services.Screens
{
    public class ScreenService : IScreenService
    {
        private readonly ApplicationDbContext dbContext;

        public ScreenService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<ScreenDto>> GetAllScreensAsync()
        {
            var query = dbContext.Screens.AsQueryable();
            var screens = await query.Select(x => new ScreenDto
            {
                Id = x.Id,
                Cinema = new CinemaDto.Index
                {
                    Name = x.Cinema.Name,
                },
                Name = x.Name,
                SeatCapacity = x.SeatCapacity,
            }).ToListAsync();

            return screens;
        }

        public async Task<ScreenDto> GetScreenAsync(int screenId)
        {
            ScreenDto? screen = await dbContext.Screens.Select(x => new ScreenDto
            {
                Id = x.Id,
                Cinema = new CinemaDto.Index
                {
                    Name = x.Cinema.Name,
                },
                Name = x.Name,
                SeatCapacity = x.SeatCapacity,
            }).SingleOrDefaultAsync(x => x.Id == screenId);

            if (screen is null)
                throw new EntityNotFoundException(nameof(screen), screenId);

            return screen;
        }
    }
}
