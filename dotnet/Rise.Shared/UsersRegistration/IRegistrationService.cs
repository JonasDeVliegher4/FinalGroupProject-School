namespace Rise.Shared.UsersRegistration;

public interface IRegistrationService
{
    Task AddUserAsync(AccountDto model);

}