using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Events.Customers
{
    public sealed record CustomerKycUpdatedEvent : DomainEvent
    {
        public CustomerID CustomerId { get; init; }
        public KycLevel OldLevel { get; init; }
        public KycLevel NewLevel { get; init; }

        public CustomerKycUpdatedEvent(
            CustomerID customerId,
            KycLevel oldLevel,
            KycLevel newLevel)
        {
            CustomerId = customerId;
            OldLevel = oldLevel;
            NewLevel = newLevel;
        }
    }
}
