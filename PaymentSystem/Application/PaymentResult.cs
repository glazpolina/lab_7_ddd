using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem.Application
{
    public record PaymentResult
    {
        public bool IsSuccess { get; init; }
        public string? ErrorMessage { get; init; }
        public Guid OrderId { get; init; }
        public decimal Amount { get; init; }

        public static PaymentResult Success(Guid orderId, decimal amount)
            => new() { IsSuccess = true, OrderId = orderId, Amount = amount };

        public static PaymentResult Failure(Guid orderId, string errorMessage)
            => new() { IsSuccess = false, OrderId = orderId, ErrorMessage = errorMessage };
    }
}
