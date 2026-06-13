using Rise.Shared.Cinemas;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Rise.Client.Mock
{
    public class MockCinemaService : ICinemaService
    {
        // Mock GetIndexAsync to return a list of cinema indexes
        public Task<IEnumerable<CinemaDto.Index>> GetIndexAsync()
        {
            var mockCinemas = new List<CinemaDto.Index>
            {
                new CinemaDto.Index
                {
                    Id = 1,
                    Name = "Cinema One"
                },
                new CinemaDto.Index
                {
                    Id = 2,
                    Name = "Cinema Two"
                },
                new CinemaDto.Index
                {
                    Id = 3,
                    Name = "Cinema Three"
                }
            };

            return Task.FromResult(mockCinemas.AsEnumerable());
        }

        // Mock GetDetailAsync to return detailed information for a specific cinema
        public Task<CinemaDto.Detail> GetDetailAsync(int cinemaId)
        {
            var mockDetail = new CinemaDto.Detail
            {
                Id = cinemaId,
                Name = $"Cinema {cinemaId}",
                Phone = $"555-1234-{cinemaId}",
                Address = new AddressDto
                {
                    Street = "Main Street",
                    Nr = $"{cinemaId}",
                    City = "Cityville",
                    PostalCode = "12345"
                }
            };

            return Task.FromResult(mockDetail);
        }

        public Task<IEnumerable<CinemaDto.Detail>> GetAllDetailsAsync()
        {
            var mockCinemaDetails = new List<CinemaDto.Detail>
            {
                new CinemaDto.Detail
                {
                    Id = 1,
                    Name = "Cinema 1",
                    Phone = "555-1234-345",
                    Address = new AddressDto
                    {
                        Street = "Main Street",
                        Nr = "1",
                        City = "Cityville",
                        PostalCode = "12345"
                    }
                },
                new CinemaDto.Detail
                {
                    Id = 2,
                    Name = "Cinema 2",
                    Phone = "555-1234-346",
                    Address = new AddressDto
                    {
                        Street = "Main Street",
                        Nr = "2",
                        City = "Cityville",
                        PostalCode = "12345"
                    }
                },
                new CinemaDto.Detail
                {
                    Id = 3,
                    Name = "Cinema 3",
                    Phone = "555-1234-347",
                    Address = new AddressDto
                    {
                        Street = "Main Street",
                        Nr = "35",
                        City = "Cityville",
                        PostalCode = "12345"
                    }
                }
            };

            return Task.FromResult(mockCinemaDetails.AsEnumerable());
        }
    }
}