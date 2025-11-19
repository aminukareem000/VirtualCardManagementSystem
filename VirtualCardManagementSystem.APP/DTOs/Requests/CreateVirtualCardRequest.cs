using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.APP.DTOs.Requests
{
    public sealed record CreateVirtualCardRequest
    {
        public Guid CustomerId { get; init; }
        public string Currency { get; init; }
        public decimal SpendingLimit { get; init; }
        public decimal DailyLimit { get; init; }
        public int ExpiryMonths { get; init; } = 36; // Default 3 years
    }

}
