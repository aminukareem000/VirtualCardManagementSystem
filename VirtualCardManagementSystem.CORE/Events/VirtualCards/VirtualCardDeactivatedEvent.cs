using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Events.VirtualCards
{
    public sealed record VirtualCardDeactivatedEvent : DomainEvent
    {
        public VirtualAccountID CardId { get; init; }
        public CustomerID CustomerId { get; init; }
        public string Reason { get; init; }

        public VirtualCardDeactivatedEvent(
            VirtualAccountID cardId,
            CustomerID customerId,
            string reason = null)
        {
            CardId = cardId;
            CustomerId = customerId;
            Reason = reason;
        }
    }
}
