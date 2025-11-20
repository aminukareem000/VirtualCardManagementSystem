using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Events.Fundings
{
    public sealed record CardFundedEvent : DomainEvent
    {
        public VirtualAccountID CardId { get; init; }
        public CustomerID CustomerId { get; init; }
        public Money Amount { get; init; }
        public Money NewBalance { get; init; }

        public CardFundedEvent(
            VirtualAccountID cardId,
            CustomerID customerId,
            Money amount,
            Money newBalance)
        {
            CardId = cardId;
            CustomerId = customerId;
            Amount = amount;
            NewBalance = newBalance;
        }
    }
}
