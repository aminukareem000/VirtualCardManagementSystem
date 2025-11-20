using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.APP.DTOs.Requests
{
    public sealed record FundCardRequest
    {
        public Guid CardId { get; init; }
        public Guid CustomerId { get; init; }
        public decimal Amount { get; init; }
        public string Currency { get; init; }
    }
}
