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
    public sealed record AccountLimitIncreaseRejectedEvent : DomainEvent
    {
        public PermissionRequestID RequestId { get; init; }
        public CustomerID CustomerId { get; init; }
        public UserID RejectedBy { get; init; }
        public string RejectionReason { get; init; }

        public AccountLimitIncreaseRejectedEvent(
            PermissionRequestID requestId,
            CustomerID customerId,
            UserID rejectedBy,
            string rejectionReason)
        {
            RequestId = requestId;
            CustomerId = customerId;
            RejectedBy = rejectedBy;
            RejectionReason = rejectionReason;
        }
    }
}
