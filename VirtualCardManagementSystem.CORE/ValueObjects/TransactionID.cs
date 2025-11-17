using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.CORE.ValueObjects
{
    public sealed record TransactionID
    {
        public Guid Value { get; init; }

        public TransactionID(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("TransactionId cannot be empty", nameof(value));

            Value = value;
        }

        public static TransactionID NewId() => new TransactionID(Guid.NewGuid());

        public override string ToString() => Value.ToString();
    }
}
