using Microsoft.EntityFrameworkCore;
using Rise.Domain.Exceptions;
using Rise.Persistence;
using Rise.Shared.Cinemas;

namespace Rise.Services.Cinemas
{
    public class CinemaService : ICinemaService
    {
        private readonly ApplicationDbContext dbContext;

        public CinemaService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<CinemaDto.Detail> GetDetailAsync(int cinemaId)
        {
            CinemaDto.Detail? cinema = await dbContext.Cinemas.Select(x => new CinemaDto.Detail
            {
                Id = x.Id,
                Name = x.Name,
                Phone = x.Phone,
                Address = new AddressDto
                {
                    Street = x.Address.Street,
                    Nr = x.Address.Nr,
                    City = x.Address.City,
                    PostalCode = x.Address.PostalCode,
                }, 
            }).SingleOrDefaultAsync(x => x.Id == cinemaId);

            if (cinema is null)
                throw new EntityNotFoundException(nameof(cinema), cinemaId);

            return cinema;
        }

        public async Task<IEnumerable<CinemaDto.Index>> GetIndexAsync()
        {
            var query = dbContext.Cinemas.AsQueryable();
            var cinemas = await query.Select(x => new CinemaDto.Index
            {
                Id = x.Id,
                Name = x.Name,
            }).ToListAsync();

            return cinemas;
        }
        public async Task<IEnumerable<CinemaDto.Detail>> GetAllDetailsAsync()
        {
            var query = dbContext.Cinemas.AsQueryable();
            var cinemas = await query.Select(x => new CinemaDto.Detail
            {
                Id = x.Id,
                Name = x.Name,
                Phone = x.Phone,
                Address = new AddressDto
                {
                    Street = x.Address.Street,
                    Nr = x.Address.Nr,
                    City = x.Address.City,
                    PostalCode = x.Address.PostalCode,
                },
            }).ToListAsync();

            return cinemas;
        }
    }
}
