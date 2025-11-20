using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.APP.DTOs.Responses
{
    public sealed record TransactionResponse
    {
        public Guid TransactionId { get; init; }
        public Guid CardId { get; init; }
        public decimal Amount { get; init; }
        public string Currency { get; init; }
        public string Status { get; init; }
        public string Type { get; init; }
        public string Description { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
