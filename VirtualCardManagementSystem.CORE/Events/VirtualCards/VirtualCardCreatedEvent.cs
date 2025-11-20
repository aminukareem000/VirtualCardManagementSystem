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
    public sealed record VirtualCardCreatedEvent : DomainEvent
    {
        public VirtualAccountID CardId { get; init; }
        public CustomerID CustomerId { get; init; }
        public string MaskedCardNumber { get; init; }
        public string Currency { get; init; }
        public decimal SpendingLimit { get; init; }

        public VirtualCardCreatedEvent(
            VirtualAccountID virtualcardId,
            CustomerID customerId,
            string maskedCardNumber,
            string currency,
            decimal spendingLimit)
        {
            CardId = virtualcardId;
            CustomerId = customerId;
            MaskedCardNumber = maskedCardNumber;
            Currency = currency;
            SpendingLimit = spendingLimit;
        }
    }
}
