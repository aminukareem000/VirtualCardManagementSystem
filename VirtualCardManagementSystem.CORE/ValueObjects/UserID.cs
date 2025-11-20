using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.CORE.Enum;

public sealed record UserID
{
    public Guid Value { get; init; }

    public UserID(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("UserId cannot be empty", nameof(value));

        Value = value;
    }

    public static UserID NewId() => new UserID(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}
