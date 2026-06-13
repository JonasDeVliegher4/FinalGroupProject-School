using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace Rise.Shared.UsersRegistration;

public class AccountDto
{
    public string? Email { get; init; }
    public string? Password { get; init; }
    public int PreferredCinema { get; set; }
    public class Validator : AbstractValidator<AccountDto>
    {
        public Validator()
        {
            RuleFor(x => x.Email).NotEmpty().WithMessage("Email mag niet leeg zijn.").EmailAddress().WithMessage("Incorrecte Email.");
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password mag niet leeg zijn.");
            RuleFor(x => x.PreferredCinema).NotNull().WithMessage("Er is geen cinema toegekent.");
        }
    }
    
}