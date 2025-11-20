using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.APP.DTOs.Responses
{
    public sealed record CustomerResponse
    {
        public Guid CustomerId { get; init; }
        public string FullName { get; init; }
        public string Email { get; init; }
        public string KycLevel { get; init; }
        public decimal WalletBalance { get; init; }
        public string Currency { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
