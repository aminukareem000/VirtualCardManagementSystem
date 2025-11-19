namespace VirtualCardManagement.Core.Entities
{
    using VirtualCardManagementSystem.CORE.Entities;
    using VirtualCardManagementSystem.CORE.Enum;
    using VirtualCardManagementSystem.CORE.Events.Base;
    using VirtualCardManagementSystem.CORE.Events.Customers;
    using VirtualCardManagementSystem.CORE.Exceptions;
    using VirtualCardManagementSystem.CORE.Interface;
    using VirtualCardManagementSystem.CORE.ValueObjects;
    using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

    
    /// Customer Entity - Represents a bank customer (real-world person)
    
    public class Customer : IEntity
    {
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public CustomerID CustomerId { get; private set; }
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public KycLevel KycLevel { get; private set; }
        public Money WalletBalance { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<VirtualCard> _virtualCards = new();
        public IReadOnlyCollection<VirtualCard> VirtualCards => _virtualCards.AsReadOnly();

        private readonly List<Funding> _fundings = new();
        public IReadOnlyCollection<Funding> Fundings => _fundings.AsReadOnly();

        private Customer() { }

        public Customer(CustomerID customerId, string fullName, string email,
                       string passwordHash, KycLevel kycLevel, Money initialBalance)
        {
            CustomerId = customerId ?? throw new ArgumentNullException(nameof(customerId));
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
            KycLevel = kycLevel;
            WalletBalance = initialBalance ?? throw new ArgumentNullException(nameof(initialBalance));
            CreatedAt = DateTime.UtcNow;

            // Raise domain event
            AddDomainEvent(new CustomerRegisteredEvent(
                customerId,
                fullName,
                email,
                initialBalance.Currency));
        }

        public void UpdateKycLevel(KycLevel newLevel)
        {
            if (newLevel < KycLevel)
                throw new ("Cannot downgrade KYC level");

            var oldLevel = KycLevel;
            KycLevel = newLevel;

            AddDomainEvent(new CustomerKycUpdatedEvent(CustomerId, oldLevel, newLevel));
        }

        public void CreditWallet(Money amount)
        {
            if (amount.Currency != WalletBalance.Currency)
                throw new InvalidCurrencyException(WalletBalance.Currency, amount.Currency);

            WalletBalance = WalletBalance.Add(amount);
        }

        public void DebitWallet(Money amount)
        {
            if (amount.Currency != WalletBalance.Currency)
                throw new InvalidCurrencyException(WalletBalance.Currency, amount.Currency);

            if (amount.IsGreaterThan(WalletBalance))
                throw new InsufficientBalanceException(amount, WalletBalance);

            WalletBalance = WalletBalance.Subtract(amount);
        }

        public void AddDomainEvent(IDomainEvent eventItem) => _domainEvents.Add(eventItem);
        public void RemoveDomainEvent(IDomainEvent eventItem) => _domainEvents.Remove(eventItem);
        public void ClearDomainEvents() => _domainEvents.Clear();
    }
}