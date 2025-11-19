using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.ValueObjects;

namespace VirtualCardManagementSystem.CORE.Events.Transactions
{
    public sealed record TransactionProcessedEvent : DomainEvent
    {
        public TransactionID TransactionId { get; init; }
        public VirtualAccountID CardId { get; init; }
        public Money Amount { get; init; }
        public TransactionType Type { get; init; }
        public string Description { get; init; }

        public TransactionProcessedEvent(
            TransactionID transactionId,
            VirtualAccountID cardId,
            Money amount,
            TransactionType type,
            string description)
        {
            TransactionId = transactionId;
            CardId = cardId;
            Amount = amount;
            Type = type;
            Description = description;
        }
    }
}
