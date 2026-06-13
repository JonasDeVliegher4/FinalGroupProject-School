using FluentValidation;
using Rise.Shared.Cinemas;

namespace Rise.Shared.Users;
public class UserDto
{
    public class Index
    {
        public int Id { get; set; }
        public required string Email { get; set; }
        public string AuthId { get; set; }
    
        public CinemaDto.Index? FavoriteCinema { get; set; }
    }

    public class Detail{
        public int Id { get; set; }
        public required string Email { get; set; }
        public CinemaDto.Index? FavoriteCinema { get; set; }
        public string AuthId { get; set; }
        //public bool? IsBlocked { get; set; }
    }

    public class Mutate
    {
        public int Id { get; set; }
        public string? Email { get; set; }
        public int? FavoriteCinema { get; set; }

        public class Validator : AbstractValidator<Mutate>
        {
            public Validator()
            {
                RuleFor(x => x.Id).NotEmpty();
                RuleFor(x => x.Email).NotEmpty().WithMessage("Email mag niet leeg zijn.").EmailAddress().WithMessage("Incorrecte Email.");
                RuleFor(x => x.FavoriteCinema).NotNull().WithMessage("Er is geen cinema toegekent.");
            }
        }
    }
}