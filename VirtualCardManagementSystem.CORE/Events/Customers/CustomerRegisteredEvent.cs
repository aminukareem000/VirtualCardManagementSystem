using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.Events.Base;
using VirtualCardManagementSystem.CORE.ValueObjects.CustomerID;

namespace VirtualCardManagementSystem.CORE.Events.Customers
{
    public sealed record CustomerRegisteredEvent : DomainEvent
    {
       
        public CustomerID CustomerID { get; private set; }
        public string FullName { get; init; }
        public string Email { get; init; }
        public string Currency { get; init; }

        public CustomerRegisteredEvent(
            CustomerID customerId,
            string fullName,
            string email,
            string currency)
        {
            CustomerID = customerId;
            FullName = fullName;
            Email = email;
            Currency = currency;
        }
    }
}
