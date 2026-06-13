using Rise.Shared.Cinemas;

namespace Rise.Shared.Screens
{
    public class ScreenDto
    {
        public int Id { get; set; }
        public CinemaDto.Index? Cinema { get; set; }
        public string? Name { get; set; }
        public int SeatCapacity { get; set; }
    }
}
