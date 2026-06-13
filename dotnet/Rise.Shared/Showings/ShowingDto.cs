using Rise.Shared.Cinemas;
using Rise.Shared.Screens;
using Rise.Shared.Shows;

namespace Rise.Shared.Showings
{
    public class ShowingDto
    {
        public class Index
        {
            public int Id { get; set; }
            public CinemaDto.Index? Cinema { get; set; }
            public ShowDto.Index? Show { get; set; }
            public DateTime ShowTime { get; set; }
            public DateTime ShowDate { get; set; }
        }

        public class Detail
        {
            public int Id { get; set; }
            public ScreenDto? Screen { get; set; }
            public CinemaDto.Index? Cinema { get; set; }
            public ShowDto.Detail? Show { get; set; }
            public DateTime ShowTime { get; set; }
            public DateTime ShowDate { get; set; }
            public double Price { get; set; }
        }
    }
}
