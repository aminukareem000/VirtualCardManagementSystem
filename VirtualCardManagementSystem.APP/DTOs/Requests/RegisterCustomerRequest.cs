using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.APP.DTOs.Requests
{
    public sealed record RegisterCustomerRequest
    {
        public string FullName { get; init; }
        public string Email { get; init; }
        public string Password { get; init; }
        public string Currency { get; init; }
        public decimal InitialBalance { get; init; }
    }
}
