using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.CORE.ValueObjects.CustomerID
{
    public sealed record CustomerID
    {
        public Guid Value { get; init; }

        public CustomerID(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("CustomerID cannot be empty", nameof(value));

            Value = value;
        }

        public static CustomerID NewId() => new CustomerID(Guid.NewGuid());

        public override string ToString() => Value.ToString();
    }

}
