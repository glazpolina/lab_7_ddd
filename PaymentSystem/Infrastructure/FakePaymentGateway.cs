using PaymentSystem.Application;
using PaymentSystem.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem.Infrastructure
{
    public class FakePaymentGateway : IPaymentGateway
    {
        private readonly HashSet<Guid> _processedOrders = [];
        private bool _shouldFail = false;

        public void SetShouldFail(bool shouldFail) => _shouldFail = shouldFail;

        public bool Charge(Guid orderId, Money amount)
        {
            if (_shouldFail) return false;
            if (_processedOrders.Contains(orderId)) return false;
            _processedOrders.Add(orderId);
            Console.WriteLine($"Charged {amount} for order {orderId}");
            return true;
        }
    }
}
