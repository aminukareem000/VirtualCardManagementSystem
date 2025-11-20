namespace VirtualCardManagement.Core.Entities
{
 
    using VirtualCardManagementSystem.CORE.Entities;
    using VirtualCardManagementSystem.CORE.Enum;
    using VirtualCardManagementSystem.CORE.Events.Base;
    using VirtualCardManagementSystem.CORE.Events.Fundings;
    using VirtualCardManagementSystem.CORE.Events.VirtualCards;
    using VirtualCardManagementSystem.CORE.Exceptions;
    using VirtualCardManagementSystem.CORE.Interface;
    using VirtualCardManagementSystem.CORE.ValueObjects;
    using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

    //public class VirtualCard : IEntity
        public class VirtualCard
    {
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public VirtualAccountID CardId { get; private set; }
        public CustomerID CustomerId { get; private set; }
        public string CardNumber { get; private set; }
        public string MaskedCardNumber { get; private set; }
        public string Cvv { get; private set; }
        public DateTime ExpiryDate { get; private set; }
        public string Currency { get; private set; }
        public Money SpendingLimit { get; private set; }
        public Money DailyLimit { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsFrozen { get; private set; }
        public Money Balance { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<Transaction> _transactions = new();
        public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

        public Customer Customer { get; private set; }

        private VirtualCard() { }

        public VirtualCard(VirtualAccountID cardId, CustomerID customerId,
                          string cardNumber, string maskedCardNumber, string cvv,
                          DateTime expiryDate, string currency,
                          Money spendingLimit, Money dailyLimit)
        {
            CardId = cardId ?? throw new ArgumentNullException(nameof(cardId));
            CustomerId = customerId ?? throw new ArgumentNullException(nameof(customerId));
            CardNumber = cardNumber ?? throw new ArgumentNullException(nameof(cardNumber));
            MaskedCardNumber = maskedCardNumber ?? throw new ArgumentNullException(nameof(maskedCardNumber));
            Cvv = cvv ?? throw new ArgumentNullException(nameof(cvv));
            ExpiryDate = expiryDate;
            Currency = currency ?? throw new ArgumentNullException(nameof(currency));
            SpendingLimit = spendingLimit ?? throw new ArgumentNullException(nameof(spendingLimit));
            DailyLimit = dailyLimit ?? throw new ArgumentNullException(nameof(dailyLimit));
            Balance = Money.Zero(currency);
            IsActive = false;
            IsFrozen = false;
            CreatedAt = DateTime.UtcNow;

            AddDomainEvent(new VirtualCardCreatedEvent(
                cardId, customerId, maskedCardNumber, currency, spendingLimit.Amount));
        }

        public void Activate()
        {
            if (IsFrozen)
                throw new CardFrozenException(CardId);

            IsActive = true;
            AddDomainEvent(new VirtualCardActivatedEvent(CardId, CustomerId, MaskedCardNumber));
        }

        public void Deactivate(string reason = null)
        {
            IsActive = false;
            AddDomainEvent(new VirtualCardDeactivatedEvent(CardId, CustomerId, reason));
        }

        public void Freeze(UserID frozenBy, string reason = null)
        {
            IsFrozen = true;
            IsActive = false;
            AddDomainEvent(new VirtualCardFrozenEvent(CardId, CustomerId, frozenBy, reason));
        }

        public void Unfreeze(UserID unfrozenBy)
        {
            IsFrozen = false;
            AddDomainEvent(new VirtualCardUnfrozenEvent(CardId, CustomerId, unfrozenBy));
        }

        public void FundCard(Money amount)
        {
            if (amount.Currency != Balance.Currency)
                throw new InvalidCurrencyException(Balance.Currency, amount.Currency);

            Balance = Balance.Add(amount);
            AddDomainEvent(new CardFundedEvent(CardId, CustomerId, amount, Balance));
        }

        public void DebitCard(Money amount)
        {
            if (!IsActive)
                throw new CardNotActiveException(CardId);

            if (IsFrozen)
                throw new CardFrozenException(CardId);

            if (amount.Currency != Balance.Currency)
                throw new InvalidCurrencyException(Balance.Currency, amount.Currency);

            if (amount.IsGreaterThan(Balance))
                throw new InsufficientBalanceException(amount, Balance);

            if (amount.IsGreaterThan(SpendingLimit))
                throw new SpendingLimitExceededException(amount, SpendingLimit);

            Balance = Balance.Subtract(amount);
        }

        public bool IsExpired() => DateTime.UtcNow > ExpiryDate;

        public void AddDomainEvent(IDomainEvent eventItem) => _domainEvents.Add(eventItem);
        public void RemoveDomainEvent(IDomainEvent eventItem) => _domainEvents.Remove(eventItem);
        public void ClearDomainEvents() => _domainEvents.Clear();
    }
}