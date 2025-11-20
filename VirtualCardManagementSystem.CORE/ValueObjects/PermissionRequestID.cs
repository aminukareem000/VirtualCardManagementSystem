using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.CORE.ValueObjects
{
    public sealed record PermissionRequestID
    {
        public Guid Value { get; init; }

        public PermissionRequestID(Guid value)
        {
            if (value == Guid.Empty)
                throw new ArgumentException("PermissionRequestId cannot be empty", nameof(value));

            Value = value;
        }

        public static PermissionRequestID NewId() => new PermissionRequestID(Guid.NewGuid());

        public override string ToString() => Value.ToString();
    }
}
