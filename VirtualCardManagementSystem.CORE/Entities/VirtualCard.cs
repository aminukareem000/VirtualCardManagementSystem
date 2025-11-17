using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Entities
{
    public class VirtualCard
    {
        public VirtualAccountID virtualcardId { get; private set; }
        public UserID UserId { get; private set; }
        public CustomerID customerID { get; private set; }
        public string CardNumber { get; private set; } // Encrypted
        public string MaskedCardNumber { get; private set; } // e.g., ****1234
        public string Cvv { get; private set; } // Encrypted
        public DateTime ExpiryDate { get; private set; }
        public string Currency { get; private set; }
        public Money SpendingLimit { get; private set; }
        public Money DailyLimit { get; private set; }
        public bool IsActive { get; private set; }
        public bool IsFrozen { get; private set; }
        public Money Balance { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation properties
        private readonly List<Transaction> _transactions = new();
        public IReadOnlyCollection<Transaction> Transactions => _transactions.AsReadOnly();

        private readonly List<Funding> _fundings = new();
        public IReadOnlyCollection<Funding> Fundings => _fundings.AsReadOnly();

        // Reference to parent User
        public User User { get; private set; }

        // Private constructor for EF Core
        //private VirtualCard() { }

        public VirtualCard(VirtualAccountID virtualcardId, UserID userID, CustomerID customerID, string cardNumber,
                          string maskedCardNumber, string cvv, DateTime expiryDate,
                          string currency, Money spendingLimit, Money dailyLimit)
        {
            virtualcardId = virtualcardId ?? throw new ArgumentNullException(nameof(virtualcardId));
            userID = userID ?? throw new ArgumentNullException(nameof(userID));
            CardNumber = cardNumber ?? throw new ArgumentNullException(nameof(cardNumber));
            MaskedCardNumber = maskedCardNumber ?? throw new ArgumentNullException(nameof(maskedCardNumber));
            Cvv = cvv ?? throw new ArgumentNullException(nameof(cvv));
            ExpiryDate = expiryDate;
            Currency = currency ?? throw new ArgumentNullException(nameof(currency));
            SpendingLimit = spendingLimit ?? throw new ArgumentNullException(nameof(spendingLimit));
            DailyLimit = dailyLimit ?? throw new ArgumentNullException(nameof(dailyLimit));
            Balance = Money.Zero(currency);
            IsActive = false; // Cards start inactive
            IsFrozen = false;
            CreatedAt = DateTime.UtcNow;
        }

        // Domain methods
        public void Activate()
        {
            if (IsFrozen)
                throw new InvalidOperationException("Cannot activate a frozen card");

            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void Freeze()
        {
            IsFrozen = true;
            IsActive = false;
        }

        public void Unfreeze()
        {
            IsFrozen = false;
        }

        public void FundCard(Money amount)
        {
            if (amount.Currency != Balance.Currency)
                throw new InvalidOperationException("Currency mismatch");

            Balance = Balance.Add(amount);
        }

        public void DebitCard(Money amount)
        {
            if (!IsActive)
                throw new InvalidOperationException("Card is not active");

            if (IsFrozen)
                throw new InvalidOperationException("Card is frozen");

            if (amount.Currency != Balance.Currency)
                throw new InvalidOperationException("Currency mismatch");

            if (amount.IsGreaterThan(Balance))
                throw new InvalidOperationException("Insufficient card balance");

            if (amount.IsGreaterThan(SpendingLimit))
                throw new InvalidOperationException("Exceeds spending limit");

            Balance = Balance.Subtract(amount);
        }

        public void UpdateSpendingLimit(Money newLimit)
        {
            if (newLimit.Currency != Currency)
                throw new InvalidOperationException("Currency mismatch");

            SpendingLimit = newLimit;
        }

        public void UpdateDailyLimit(Money newLimit)
        {
            if (newLimit.Currency != Currency)
                throw new InvalidOperationException("Currency mismatch");

            DailyLimit = newLimit;
        }

        public void AddTransaction(Transaction transaction)
        {
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            _transactions.Add(transaction);
        }

        public void AddFunding(Funding funding)
        {
            if (funding == null)
                throw new ArgumentNullException(nameof(funding));

            _fundings.Add(funding);
        }

        public bool IsExpired() => DateTime.UtcNow > ExpiryDate;
    }

}
