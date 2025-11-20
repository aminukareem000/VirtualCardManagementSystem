
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;


namespace VirtualCardManagementSystem.CORE.Entities
{
    public class Funding
    {
        public Guid FundingID { get;  }
        public CustomerID CustomerID { get; }
        public VirtualAccountID VirtualAccountID { get; }
       
        public Money Amount { get; private set; }
        public FundingType Type { get; private set; }
        public DateTime CreatedAt { get; private set; }

       
        

        // Private constructor for EF Core
        //private Funding() { }

        public Funding(Guid fundingId, CustomerID customerId, VirtualAccountID virtualcardId,
                      Money amount, FundingType type)
        {
            FundingID = fundingId;
            CustomerID = customerId ?? throw new ArgumentNullException(nameof(customerId));
            VirtualAccountID = virtualcardId ?? throw new ArgumentNullException(nameof(virtualcardId));
            Amount = amount ?? throw new ArgumentNullException(nameof(amount));
            Type = type;
            CreatedAt = DateTime.UtcNow;
        }

        public static Funding CreateWalletToCard(CustomerID customerId, VirtualAccountID virtualcardId, Money amount)
        {
            return new Funding(Guid.NewGuid(), customerId, virtualcardId, amount, FundingType.WalletToCard);
        }

        public static Funding CreateCardToWallet(CustomerID customerId, VirtualAccountID virtualcardId, Money amount)
        {
            return new Funding(Guid.NewGuid(), customerId, virtualcardId, amount, FundingType.CardToWallet);
        }
    }
}
