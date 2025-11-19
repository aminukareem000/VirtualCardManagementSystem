using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Events.Fundings
{
    public sealed record FundingCompletedEvent : DomainEvent
    {
        public Guid FundingId { get; init; }
        public CustomerID CustomerId { get; init; }
        public VirtualAccountID CardId { get; init; }
        public Money Amount { get; init; }
        public FundingType Type { get; init; }

        public FundingCompletedEvent(
            Guid fundingId,
            CustomerID customerId,
            VirtualAccountID cardId,
            Money amount,
            FundingType type)
        {
            FundingId = fundingId;
            CustomerId = customerId;
            CardId = cardId;
            Amount = amount;
            Type = type;
        }
    }
}
