using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.APP.DTOs.Responses
{
    public sealed record VirtualCardResponse
    {
        public Guid CardId { get; init; }
        public Guid CustomerId { get; init; }
        public string MaskedCardNumber { get; init; }
        public DateTime ExpiryDate { get; init; }
        public string Currency { get; init; }
        public decimal SpendingLimit { get; init; }
        public decimal DailyLimit { get; init; }
        public decimal Balance { get; init; }
        public bool IsActive { get; init; }
        public bool IsFrozen { get; init; }
        public DateTime CreatedAt { get; init; }
    }
}
