using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Events.Customers
{
    public sealed record AccountLimitIncreaseRequestedEvent : DomainEvent
    {
        public PermissionRequestID RequestId { get; init; }
        public CustomerID CustomerId { get; init; }
        public CustomerType CustomerType { get; init; }
        public int CurrentLimit { get; init; }
        public int RequestedAdditionalAccounts { get; init; }
        public string Reason { get; init; }

        public AccountLimitIncreaseRequestedEvent(
            PermissionRequestID requestId,
            CustomerID customerId,
            CustomerType customerType,
            int currentLimit,
            int requestedAdditionalAccounts,
            string reason)
        {
            RequestId = requestId;
            CustomerId = customerId;
            CustomerType = customerType;
            CurrentLimit = currentLimit;
            RequestedAdditionalAccounts = requestedAdditionalAccounts;
            Reason = reason;
        }
    }
}
