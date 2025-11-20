using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.Exceptions;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagement.Core.Exceptions
{
    public sealed class AccountLimitExceededException : DomainException
    {
        public CustomerID CustomerId { get; }
        public CustomerType CustomerType { get; }
        public int CurrentLimit { get; }
        public int CurrentCount { get; }

        public AccountLimitExceededException(
            CustomerID customerId,
            CustomerType customerType,
            int currentLimit,
            int currentCount)
            : base($"Account limit exceeded. Customer type '{customerType}' is limited to {currentLimit} accounts. Current count: {currentCount}. Approval required for more accounts.")
        {
            CustomerId = customerId;
            CustomerType = customerType;
            CurrentLimit = currentLimit;
            CurrentCount = currentCount;
        }
    }

}
