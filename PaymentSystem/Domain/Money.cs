using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem.Domain
{
    public record Money
    {
        public decimal Amount { get; }
        public string Currency { get; }

        public Money(decimal amount, string currency = "RUB")
        {
            if (amount < 0) throw new ArgumentException("Amount cannot be negative");
            Amount = amount;
            Currency = currency;
        }

        public Money Add(Money other)
        {
            if (Currency != other.Currency) throw new InvalidOperationException("Cannot add money with different currencies");
            return new Money(Amount + other.Amount, Currency);
        }

        public override string ToString() => $"{Amount:N2} {Currency}";
    }
}
