using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VirtualCardManagementSystem.CORE.ValueObjects
{
    public sealed record Money
    {
        public string Currency { get; init; }
        public decimal Amount { get; init; }

        public Money(string currency, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency cannot be null or empty", nameof(currency));

            if (amount < 0)
                throw new ArgumentException("Amount cannot be negative", nameof(amount));

            Currency = currency.ToUpperInvariant();
            Amount = amount;
        }

        public Money Add(Money other)
        {
            if (Currency != other.Currency)
                throw new InvalidOperationException($"Cannot add different currencies: {Currency} and {other.Currency}");

            return new Money(Currency, Amount + other.Amount);
        }

        public Money Subtract(Money other)
        {
            if (Currency != other.Currency)
                throw new InvalidOperationException($"Cannot subtract different currencies: {Currency} and {other.Currency}");

            return new Money(Currency, Amount - other.Amount);
        }

        public bool IsGreaterThan(Money other)
        {
            if (Currency != other.Currency)
                throw new InvalidOperationException($"Cannot compare different currencies: {Currency} and {other.Currency}");

            return Amount > other.Amount;
        }

        public bool IsLessThanOrEqual(Money other)
        {
            if (Currency != other.Currency)
                throw new InvalidOperationException($"Cannot compare different currencies: {Currency} and {other.Currency}");

            return Amount <= other.Amount;
        }

        public static Money Zero(string currency) => new Money(currency, 0);

        public override string ToString() => $"{Amount:N2} {Currency}";
    }

}
