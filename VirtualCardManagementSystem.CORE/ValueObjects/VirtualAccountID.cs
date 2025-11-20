using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.CORE.ValueObjects
{
    public sealed record VirtualAccountID
    {
        public Guid Value { get; init; }

        public VirtualAccountID(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("VirtualAccountId cannot be empty", nameof(value));

            Value = value;
        }

        public static VirtualAccountID NewId() => new VirtualAccountID(Guid.NewGuid());

        public override string ToString() => Value.ToString();
    }

}
