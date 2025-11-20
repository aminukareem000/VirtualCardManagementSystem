using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Enum;

namespace VirtualCardManagementSystem.CORE.ValueObjects
{
    public sealed record AccountLimit
    {
        public CustomerType CustomerType { get; init; }
        public int DefaultLimit { get; init; }
        public int CurrentApprovedLimit { get; init; }
        public bool RequiresApprovalForMore { get; init; }

        private AccountLimit() { }

        public AccountLimit(CustomerType customerType, int defaultLimit, int currentApprovedLimit)
        {
            if (defaultLimit < 0)
                throw new ArgumentException("Default limit cannot be negative", nameof(defaultLimit));

            if (currentApprovedLimit < defaultLimit)
                throw new ArgumentException("Current approved limit cannot be less than default limit", nameof(currentApprovedLimit));

            CustomerType = customerType;
            DefaultLimit = defaultLimit;
            CurrentApprovedLimit = currentApprovedLimit;
            RequiresApprovalForMore = true;
        }

        
        /// Factory method to create account limit for Individual customers
        
        public static AccountLimit ForIndividual()
        {
            return new AccountLimit(CustomerType.Individual, 1, 1);
        }

        /// Factory method to create account limit for Merchant customers
        
        public static AccountLimit ForMerchant()
        {
            return new AccountLimit(CustomerType.Merchant, 10, 10);
        }

        
        /// Factory method to create account limit for Organization customers
        
        public static AccountLimit ForOrganization(int configuredLimit = 10)
        {
            if (configuredLimit <= 0)
                throw new ArgumentException("Configured limit must be greater than zero", nameof(configuredLimit));

            return new AccountLimit(CustomerType.Organization, configuredLimit, configuredLimit);
        }

        
        /// Creates a new AccountLimit with increased approved limit
        
        public AccountLimit IncreaseLimit(int additionalAccounts)
        {
            if (additionalAccounts <= 0)
                throw new ArgumentException("Additional accounts must be greater than zero", nameof(additionalAccounts));

            return new AccountLimit(
                CustomerType,
                DefaultLimit,
                CurrentApprovedLimit + additionalAccounts
            );
        }
        /// Checks if the current count exceeds the approved limit
        
        public bool CanCreateAccount(int currentAccountCount)
        {
            return currentAccountCount < CurrentApprovedLimit;
        }

        
        /// Checks if approval is required for creating more accounts
        
        public bool NeedsApproval(int currentAccountCount, int requestedCount)
        {
            return (currentAccountCount + requestedCount) > CurrentApprovedLimit;
        }
    }
}
