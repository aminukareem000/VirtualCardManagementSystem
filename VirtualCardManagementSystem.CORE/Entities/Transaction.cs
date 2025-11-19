using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagement.Core.Entities;
using VirtualCardManagementSystem.CORE.Enum;
using VirtualCardManagementSystem.CORE.ValueObjects;

namespace VirtualCardManagementSystem.CORE.Entities
{
    public class Transaction
    {
        public TransactionID transactionId{ get; private set; }

        public VirtualAccountID vitualcardId { get; private set; }
        public Money Amount { get; private set; }
        public string Currency { get; private set; }
        public TransactionStatus Status { get; private set; }
        public TransactionType Type { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Navigation property
        public VirtualCard VirtualCard { get; private set; }

        // Private constructor for EF Core
        //private Transaction() { }

        public Transaction(TransactionID transactionId, VirtualAccountID virtualcardId,
                          Money amount, string currency, TransactionStatus status,
                          TransactionType type, string description)
        {
            transactionId = transactionId ?? throw new ArgumentNullException(nameof(transactionId));
            virtualcardId = virtualcardId ?? throw new ArgumentNullException(nameof(virtualcardId));
            Amount = amount ?? throw new ArgumentNullException(nameof(amount));
            Currency = currency ?? throw new ArgumentNullException(nameof(currency));
            Status = status;
            Type = type;
            Description = description ?? string.Empty;
            CreatedAt = DateTime.UtcNow;
        }

        // Domain methods
        public void MarkAsSuccessful()
        {
            if (Status != TransactionStatus.Pending)
                throw new InvalidOperationException("Only pending transactions can be marked as successful");

            Status = TransactionStatus.Successful;
        }

        public void Decline()
        {
            if (Status != TransactionStatus.Pending)
                throw new InvalidOperationException("Only pending transactions can be declined");

            Status = TransactionStatus.Declined;
        }

        public void Reverse()
        {
            if (Status != TransactionStatus.Successful)
                throw new InvalidOperationException("Only successful transactions can be reversed");

            Status = TransactionStatus.Reversed;
        }
    }
}

    