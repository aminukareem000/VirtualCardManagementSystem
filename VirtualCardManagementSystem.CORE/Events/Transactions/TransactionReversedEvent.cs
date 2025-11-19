using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.ValueObjects;

namespace VirtualCardManagementSystem.CORE.Events.Transactions
{
    public sealed record TransactionReversedEvent : DomainEvent
    {
        public TransactionID TransactionId { get; init; }
        public VirtualAccountID CardId { get; init; }
        public Money Amount { get; init; }
        public string Reason { get; init; }

        public TransactionReversedEvent(
            TransactionID transactionId,
            VirtualAccountID cardId,
            Money amount,
            string reason)
        {
            TransactionId = transactionId;
            CardId = cardId;
            Amount = amount;
            Reason = reason;
        }
    }
}
