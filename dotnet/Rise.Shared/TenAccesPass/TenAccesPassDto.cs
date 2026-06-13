using Rise.Shared.Users;

namespace Rise.Shared.TenAccesPass
{
    public class TenAccesPassDto
    {
        public required int Id { get; set; }
        public required UserDto.Index User { get; set; }
        public required string ActivationCode { get; set; }
        public required DateTime ValueDate { get; set; }
        public required int NumberOfUsesRemaining { get; set; }
    }
}
