using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.CORE.Enum
{
    public enum CustomerType
    {
        Individual = 1,
        Merchant = 2,
        Organization = 3
    }

    public enum ApprovalStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }
}
