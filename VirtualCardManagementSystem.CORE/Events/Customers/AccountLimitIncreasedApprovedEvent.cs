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
    public sealed record AccountLimitIncreaseApprovedEvent : DomainEvent
    {
        public PermissionRequestID RequestId { get; init; }
        public CustomerID CustomerId { get; init; }
        public int NewLimit { get; init; }
        public UserID ApprovedBy { get; init; }

        public AccountLimitIncreaseApprovedEvent(
            PermissionRequestID requestId,
            CustomerID customerId,
            int newLimit,
            UserID approvedBy)
        {
            RequestId = requestId;
            CustomerId = customerId;
            NewLimit = newLimit;
            ApprovedBy = approvedBy;
        }
    }
}
