using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;
using VirtualCardManagementSystem.CORE.ValueObjects;
using System.ComponentModel.DataAnnotations;

namespace VirtualCardManagementSystem.CORE.Entities
{
    public class Customer
    {
        public CustomerID customerId { get; private set; }
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public KycLevel KycLevel { get; private set; }
        public Money WalletBalance { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation property for related virtual cards
        private readonly List<VirtualCard> _virtualCards = new();
        public IReadOnlyCollection<VirtualCard> VirtualCards => _virtualCards.AsReadOnly();

        // Navigation property for related funding operations
        private readonly List<Funding> _fundings = new();
        public IReadOnlyCollection<Funding> Fundings => _fundings.AsReadOnly();

        // Private constructor for EF Core
        //private Customer() { }

        public Customer(CustomerID customerId, string fullName, string email, string passwordHash,
                   KycLevel kycLevel, Money initialBalance)
        {
            customerId = customerId ?? throw new ArgumentNullException(nameof(customerId));
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
            KycLevel = kycLevel;
            WalletBalance = initialBalance ?? throw new ArgumentNullException(nameof(initialBalance));
            CreatedAt = DateTime.UtcNow;
        }

        // Domain methods
        public void UpdateKycLevel(KycLevel newLevel)
        {
            if (newLevel < KycLevel)
                throw new InvalidOperationException("Cannot downgrade KYC level");

            KycLevel = newLevel;
        }

        public void CreditWallet(Money amount)
        {
            if (amount.Currency != WalletBalance.Currency)
                throw new InvalidOperationException("Currency mismatch");

            WalletBalance = WalletBalance.Add(amount);
        }

        public void DebitWallet(Money amount)
        {
            if (amount.Currency != WalletBalance.Currency)
                throw new InvalidOperationException("Currency mismatch");

            if (amount.IsGreaterThan(WalletBalance))
                throw new InvalidOperationException("Insufficient wallet balance");

            WalletBalance = WalletBalance.Subtract(amount);
        }

        public void AddVirtualCard(VirtualCard card)
        {
            if (card == null)
                throw new ArgumentNullException(nameof(card));

            _virtualCards.Add(card);
        }

        public void AddFunding(Funding funding)
        {
            if (funding == null)
                throw new ArgumentNullException(nameof(funding));

            _fundings.Add(funding);
        }
    }

}
