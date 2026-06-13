using Microsoft.EntityFrameworkCore;
using Rise.Domain.Exceptions;
using Rise.Domain.Users;
using Rise.Persistence;
using Rise.Shared.Cinemas;
using Rise.Shared.Screens;
using Rise.Shared.Showings;
using Rise.Shared.Shows;
using Rise.Shared.Tickets;
using Rise.Shared.Users;

namespace Rise.Services.Tickets
{
    public class TicketService : ITicketService
    {
        private readonly ApplicationDbContext dbContext;

        public TicketService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<TicketDto>> GetAllTicketsAsync()
        {
            var query = dbContext.Tickets.AsQueryable();
            var tickets = await query.Select(x => new TicketDto
            {
                Id = x.Id,
                Showing = new ShowingDto.Detail
                {
                    Id = x.Showing.Id,
                    Screen = new ScreenDto
                    {   
                        Id = x.Showing.Screen.Id,
                        Cinema = new CinemaDto.Index
                        {
                            Id = x.Showing.Screen.Cinema.Id,
                            Name = x.Showing.Screen.Cinema.Name,
                        },
                        Name = x.Showing.Screen.Name,
                        SeatCapacity = x.Showing.Screen.SeatCapacity,
                    },
                    Show = new ShowDto.Detail
                    {
                        Titel = x.Showing.Show.Title,
                        Poster = x.Showing.Show.Poster,
                        Duration = x.Showing.Show.Duration,
                    },
                    ShowTime = x.Showing.ShowTime,
                    ShowDate = x.Showing.ShowDate,
                    Price = x.Showing.Price,
                },
                User = new UserDto.Index
                {
                    Id = x.User.Id,
                    Email = x.User.Email,
                    AuthId = x.User.AuthId,
                }
            }).ToListAsync();

            return tickets;
        }

        public async Task<TicketDto> GetTicketAsync(int ticketId)
        {
            TicketDto? ticket = await dbContext.Tickets.Select(x => new TicketDto
            {
                Id = x.Id,
                Showing = new ShowingDto.Detail
                {
                    Screen = new ScreenDto
                    {
                        Name = x.Showing.Screen.Name,
                        SeatCapacity = x.Showing.Screen.SeatCapacity,
                    },
                    Show = new ShowDto.Detail
                    {
                        Titel = x.Showing.Show.Title,
                        Poster = x.Showing.Show.Poster,
                        Duration = x.Showing.Show.Duration,
                    },
                    ShowTime = x.Showing.ShowTime,
                    ShowDate = x.Showing.ShowDate,
                    Price = x.Showing.Price,
                },
                User = new UserDto.Index
                {
                    Id = x.User.Id,
                    Email = x.User.Email,
                    AuthId = x.User.AuthId,
                }
            }).SingleOrDefaultAsync(x => x.Id == ticketId);

            if (ticket is null)
                throw new EntityNotFoundException(nameof(ticket), ticketId);

            return ticket;
        }

        public async Task<IEnumerable<TicketDto>> GetTicketsByAuthIdAsync(string authId)
        {
            // Controleer of de gebruiker bestaat
            var userExists = await dbContext.Users.AnyAsync(u => u.AuthId == authId);
            if (!userExists)
            {
                throw new EntityNotFoundException(nameof(User), $"(authId): {authId}");
            }

            var tickets = await dbContext.Tickets
                .Where(x => x.User.AuthId == authId)
                .Select(x => new TicketDto
                {
                    Id = x.Id,
                    Showing = new ShowingDto.Detail
                    {
                        Id = x.Showing.Id,
                        Screen = new ScreenDto
                        {
                            Id = x.Showing.Screen.Id,
                            Cinema = new CinemaDto.Index
                            {
                                Id = x.Showing.Screen.Cinema.Id,
                                Name = x.Showing.Screen.Cinema.Name,
                            },
                            Name = x.Showing.Screen.Name,
                            SeatCapacity = x.Showing.Screen.SeatCapacity,
                        },
                        Cinema = new CinemaDto.Index
                        {
                            Id = x.Showing.Screen.Cinema.Id,
                            Name = x.Showing.Screen.Cinema.Name,
                        },
                        Show = new ShowDto.Detail
                        {
                            Titel = x.Showing.Show.Title,
                            Poster = x.Showing.Show.Poster,
                            Duration = x.Showing.Show.Duration,
                        },
                        ShowTime = x.Showing.ShowTime,
                        ShowDate = x.Showing.ShowDate,
                        Price = x.Showing.Price,
                    },
                    User = new UserDto.Index
                    {
                        Id = x.User.Id,
                        Email = x.User.Email,
                        AuthId = x.User.AuthId,
                        FavoriteCinema= new CinemaDto.Index{
                            Id = x.User.FavoriteCinema.Id,
                            Name= x.User.FavoriteCinema.Name
                        },
                        
                    }
                }).ToListAsync();

            return tickets;
        }
    }
}
