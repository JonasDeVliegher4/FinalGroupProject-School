namespace Rise.Domain.Cinemas;
using Rise.Domain.Addresses;

public class Cinema : Entity
{
    public string Name { get; private set; }
    public string Phone { get; private set; }
    public Address Address { get; private set; }

    // Parameterloze constructor voor EF Core
    private Cinema() { }

    public Cinema(string name, string phone, Address address)
    {
        Name = Guard.Against.NullOrWhiteSpace(name, nameof(Name));
        Phone = Guard.Against.NullOrWhiteSpace(phone, nameof(Phone));
        Address = Guard.Against.Null(address, nameof(Address));
    }
}

