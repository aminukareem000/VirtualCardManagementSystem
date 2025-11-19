using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.ValueObjects;

namespace VirtualCardManagementSystem.CORE.Events.Transactions
{
    public sealed record TransactionDeclinedEvent : DomainEvent
    {
        public TransactionID TransactionId { get; init; }
        public VirtualAccountID CardId { get; init; }
        public Money AttemptedAmount { get; init; }
        public string DeclineReason { get; init; }

        public TransactionDeclinedEvent(
            TransactionID transactionId,
            VirtualAccountID cardId,
            Money attemptedAmount,
            string declineReason)
        {
            TransactionId = transactionId;
            CardId = cardId;
            AttemptedAmount = attemptedAmount;
            DeclineReason = declineReason;
        }
    }
}
