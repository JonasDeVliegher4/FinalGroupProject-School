namespace Rise.Domain.Addresses
{
    public class Address:ValueObject
    {
        public string Street { get; } = default!;
        public string Nr { get; } = default!;
        public string City { get; } = default!;
        public string PostalCode { get; } = default!;

        public Address(string street, string nr, string city, string postalCode)
        {
            Street = Guard.Against.NullOrWhiteSpace(street, nameof(Street));
            Nr = Guard.Against.NullOrWhiteSpace(nr, nameof(Nr));
            City = Guard.Against.NullOrWhiteSpace(city, nameof(city));
            PostalCode = Guard.Against.NullOrWhiteSpace(postalCode, nameof(PostalCode));
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Street;
            yield return Nr;
            yield return City;
            yield return PostalCode;
        }
    }
}
