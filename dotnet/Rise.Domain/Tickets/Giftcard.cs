using Rise.Domain.Users;

namespace Rise.Domain.Giftcard
{
    public class Giftcard:Entity
    {
        public required User User { get; set; }
        public DateTime ValueDate { get; set; }
        public bool IsUsed { get; set; }

        public Giftcard(){}
        public Giftcard(User user, DateTime ValueDate, bool isUsed)
    {
        User = Guard.Against.Null(user, nameof(User));
        ValueDate = Guard.Against.Null(ValueDate, nameof(ValueDate));
        IsUsed = IsUsed; //Geen guard, boolean kan niet null zijn
    }
    }
}
