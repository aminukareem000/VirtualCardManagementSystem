using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.ValueObjects;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Events.VirtualCards
{
    public sealed record VirtualCardFrozenEvent : DomainEvent
    {
        public VirtualAccountID CardId { get; init; }
        public CustomerID CustomerId { get; init; }
        public string Reason { get; init; }
        public UserID FrozenBy { get; init; }

        public VirtualCardFrozenEvent(
            VirtualAccountID cardId,
            CustomerID customerId,
            UserID frozenBy,
            string reason = null)
        {
            CardId = cardId;
            CustomerId = customerId;
            FrozenBy = frozenBy;
            Reason = reason;
        }
    }

}
