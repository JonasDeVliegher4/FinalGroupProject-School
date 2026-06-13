using FluentValidation;

namespace Rise.Shared.Cinemas
{
    public class AddressDto
    {
        public string? Street { get; set; }
        public string? Nr { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }

        public class Validator : AbstractValidator<AddressDto>
        {
            public Validator()
            {
                RuleFor(x => x.Street).NotEmpty().MaximumLength(250);
                RuleFor(x => x.Nr).NotEmpty().MaximumLength(20);
                RuleFor(x => x.City).NotEmpty().MaximumLength(100);
                RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20);

            }
        }
    }
}
