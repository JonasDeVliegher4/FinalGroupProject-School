using Rise.Domain.Users;

namespace Rise.Domain.TenAccesPass
{
    public class TenAccesPass:Entity
    {
        public  User User { get; set; }
        public  string ActivationCode { get; set; }
        public  DateTime ValueDate { get; set; }
        public  int NumberOfUsesRemaining { get; set; }


        private TenAccesPass(){}
    

    public TenAccesPass(User user, string activationCode, DateTime valueDate, int numberOfUsesRemaining)
    {
        User = Guard.Against.Null(user, nameof(User));
        ActivationCode = Guard.Against.NullOrWhiteSpace(activationCode, nameof(activationCode));
        ValueDate = Guard.Against.Null(valueDate, nameof(valueDate));
        NumberOfUsesRemaining = Guard.Against.NegativeOrZero(numberOfUsesRemaining, nameof(numberOfUsesRemaining));
    }
}
}
