using System.Net.Sockets;

namespace Rise.Shared.Cinemas
{
    public class CinemaDto
    {
        public class Index
        {
            public int Id { get; set; }
            public string? Name { get; set; }

        }

        public class Detail
        {
            public int Id { get; set; }
            public string? Name { get; set; }
            public string? Phone { get; set; }
            public AddressDto? Address { get; set; }
        }
    }
}
