using VirtualCardManagement.Core.Exceptions;
using VirtualCardManagementSystem.CORE.Entities;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.Events.Customers;
using VirtualCardManagementSystem.CORE.Exceptions;
using VirtualCardManagementSystem.CORE.Interface;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;
namespace VirtualCardManagement.Core.Entities
{

    /// Customer Entity - Represents a bank customer (real-world person)

    //public class Customer : IEntity
    public class Customer
    {
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        public CustomerID CustomerId { get; private set; }
        public string FullName { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public CustomerType CustomerType { get; private set; }
        public KycLevel KycLevel { get; private set; }
        public Money WalletBalance { get; private set; }
        public AccountLimit AccountLimit { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<VirtualCard> _virtualCards = new();
        public IReadOnlyCollection<VirtualCard> VirtualCards => _virtualCards.AsReadOnly();

        private readonly List<Funding> _fundings = new();
        public IReadOnlyCollection<Funding> Fundings => _fundings.AsReadOnly();

        private readonly List<PermissionRequest> _permissionRequests = new();
        public IReadOnlyCollection<PermissionRequest> PermissionRequests => _permissionRequests.AsReadOnly();

        private Customer() { }

        public Customer(
            CustomerID customerId,
            string fullName,
            string email,
            string passwordHash,
            CustomerType customerType,
            KycLevel kycLevel,
            Money initialBalance)
        {
            CustomerId = customerId ?? throw new ArgumentNullException(nameof(customerId));
            FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
            Email = email ?? throw new ArgumentNullException(nameof(email));
            PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
            CustomerType = customerType;
            KycLevel = kycLevel;
            WalletBalance = initialBalance ?? throw new ArgumentNullException(nameof(initialBalance));
            CreatedAt = DateTime.UtcNow;

            // Set account limit based on customer type
            AccountLimit = customerType switch
            {
                CustomerType.Individual => AccountLimit.ForIndividual(),
                CustomerType.Merchant => AccountLimit.ForMerchant(),
                CustomerType.Organization => AccountLimit.ForOrganization(10), // Default 10 for orgs
                _ => throw new ArgumentException("Invalid customer type", nameof(customerType))
            };

            // Raise domain event
            AddDomainEvent(new CustomerRegisteredEvent(
                customerId,
                fullName,
                email,
                initialBalance.Currency));
        }

        /// <summary>
        /// Factory method for Individual customer with configurable organization limit
        /// </summary>
        public static Customer CreateOrganization(
            CustomerID customerId,
            string fullName,
            string email,
            string passwordHash,
            KycLevel kycLevel,
            Money initialBalance,
            int organizationAccountLimit)
        {
            var customer = new Customer(
                customerId,
                fullName,
                email,
                passwordHash,
                CustomerType.Organization,
                kycLevel,
                initialBalance);

            customer.AccountLimit = AccountLimit.ForOrganization(organizationAccountLimit);

            return customer;
        }

        /// <summary>
        /// Validates if the customer can create a new virtual card
        /// Throws exception if limit is exceeded
        /// </summary>
        public void ValidateCanCreateVirtualCard()
        {
            var currentCardCount = _virtualCards.Count;

            // Check if there's a pending approval request
            var pendingRequest = _permissionRequests
                .FirstOrDefault(pr => pr.Status == ApprovalStatus.Pending);

            if (pendingRequest != null)
            {
                throw new PendingApprovalException(pendingRequest.RequestId);
            }

            // Check if the current count is within approved limit
            if (!AccountLimit.CanCreateAccount(currentCardCount))
            {
                throw new AccountLimitExceededException(
                    CustomerId,
                    CustomerType,
                    AccountLimit.CurrentApprovedLimit,
                    currentCardCount);
            }
        }

        
        /// Request permission to increase account limit
        /// Creates a permission request that requires admin approval

        public PermissionRequest RequestAccountLimitIncrease(
            int additionalAccounts,
            string reason,
            string ipAddress,
            string deviceMetadata = null)
        {
            if (additionalAccounts <= 0)
                throw new ArgumentException("Additional accounts must be greater than zero", nameof(additionalAccounts));

            // Check if there's already a pending request
            var pendingRequest = _permissionRequests
                .FirstOrDefault(pr => pr.Status == ApprovalStatus.Pending);

            if (pendingRequest != null)
            {
                throw new PendingApprovalException(pendingRequest.RequestId);
            }

            var requestId = PermissionRequestID.NewId();
            var permissionRequest = new PermissionRequest(
                requestId,
                CustomerId,
                CustomerType,
                additionalAccounts,
                reason,
                ipAddress,
                deviceMetadata);

            _permissionRequests.Add(permissionRequest);

            // Raise domain event
            AddDomainEvent(new AccountLimitIncreaseRequestedEvent(
                requestId,
                CustomerId,
                CustomerType,
                AccountLimit.CurrentApprovedLimit,
                additionalAccounts,
                reason));

            return permissionRequest;
        }

        /// Apply approved account limit increase
        /// Should only be called after permission request is approved

        public void ApplyAccountLimitIncrease(int additionalAccounts)
        {
            if (additionalAccounts <= 0)
                throw new ArgumentException("Additional accounts must be greater than zero", nameof(additionalAccounts));

            AccountLimit = AccountLimit.IncreaseLimit(additionalAccounts);
        }

        
        /// Check if customer needs approval for requested number of accounts
        public bool NeedsApprovalForAccounts(int requestedAccountCount)
        {
            var currentCardCount = _virtualCards.Count;
            return AccountLimit.NeedsApproval(currentCardCount, requestedAccountCount);
        }

        /// Get current account usage statistics

        public (int CurrentCount, int Limit, int Available) GetAccountUsage()
        {
            var currentCount = _virtualCards.Count;
            var limit = AccountLimit.CurrentApprovedLimit;
            var available = Math.Max(0, limit - currentCount);

            return (currentCount, limit, available);
        }

        public void UpdateKycLevel(KycLevel newLevel)
        {
            if (newLevel < KycLevel)
                throw new DomainException("Cannot downgrade KYC level");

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

        public void AddVirtualCard(VirtualCard card)
        {
            if (card == null)
                throw new ArgumentNullException(nameof(card));

            // Validate before adding
            ValidateCanCreateVirtualCard();

            _virtualCards.Add(card);
        }

        public void AddDomainEvent(IDomainEvent eventItem) => _domainEvents.Add(eventItem);
        public void RemoveDomainEvent(IDomainEvent eventItem) => _domainEvents.Remove(eventItem);
        public void ClearDomainEvents() => _domainEvents.Clear();
    }
}