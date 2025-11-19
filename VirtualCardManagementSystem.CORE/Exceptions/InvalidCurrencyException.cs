using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.CORE.Exceptions
{
    public sealed class InvalidCurrencyException : DomainException
    {
        public string ExpectedCurrency { get; }
        public string ActualCurrency { get; }

        public InvalidCurrencyException(string expectedCurrency, string actualCurrency)
            : base($"Currency mismatch. Expected: {expectedCurrency}, Actual: {actualCurrency}")
        {
            ExpectedCurrency = expectedCurrency;
            ActualCurrency = actualCurrency;
        }
    }
}
