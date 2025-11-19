using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.ValueObjects;

namespace VirtualCardManagementSystem.CORE.Exceptions
{
    public sealed class InsufficientBalanceException : DomainException
    {
        public Money RequiredAmount { get; }
        public Money AvailableBalance { get; }

        public InsufficientBalanceException(Money requiredAmount, Money availableBalance)
            : base($"Insufficient balance. Required: {requiredAmount}, Available: {availableBalance}")
        {
            RequiredAmount = requiredAmount;
            AvailableBalance = availableBalance;
        }
    }
}
