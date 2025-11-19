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
    public sealed record VirtualCardUnfrozenEvent : DomainEvent
    {
        public VirtualAccountID CardId { get; init; }
        public CustomerID CustomerId { get; init; }
        public UserID UnfrozenBy { get; init; }

        public VirtualCardUnfrozenEvent(
            VirtualAccountID cardId,
            CustomerID customerId,
            UserID unfrozenBy)
        {
            CardId = cardId;
            CustomerId = customerId;
            UnfrozenBy = unfrozenBy;
        }
    }
}
