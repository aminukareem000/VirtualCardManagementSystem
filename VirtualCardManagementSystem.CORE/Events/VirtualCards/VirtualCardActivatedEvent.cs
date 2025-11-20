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
    public sealed record VirtualCardActivatedEvent : DomainEvent
    {
        public VirtualAccountID CardId { get; init; }
        public CustomerID CustomerId { get; init; }
        public string MaskedCardNumber { get; init; }

        public VirtualCardActivatedEvent(
            VirtualAccountID cardId,
            CustomerID customerId,
            string maskedCardNumber)
        {
            CardId = cardId;
            CustomerId = customerId;
            MaskedCardNumber = maskedCardNumber;
        }
    }
}
