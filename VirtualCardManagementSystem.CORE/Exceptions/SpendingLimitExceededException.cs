using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VirtualCardManagementSystem.CORE.ValueObjects;

namespace VirtualCardManagementSystem.CORE.Exceptions
{
    public sealed class SpendingLimitExceededException : DomainException
    {
        public Money AttemptedAmount { get; }
        public Money SpendingLimit { get; }

        public SpendingLimitExceededException(Money attemptedAmount, Money spendingLimit)
            : base($"Transaction amount {attemptedAmount} exceeds spending limit {spendingLimit}")
        {
            AttemptedAmount = attemptedAmount;
            SpendingLimit = spendingLimit;
        }
    }
}
