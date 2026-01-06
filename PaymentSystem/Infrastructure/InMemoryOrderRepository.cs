using PaymentSystem.Application;
using PaymentSystem.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem.Infrastructure
{
    public class InMemoryOrderRepository : IOrderRepository
    {
        private readonly Dictionary<Guid, Order> _orders = [];

        public Order? GetById(Guid orderId)
        {
            _orders.TryGetValue(orderId, out var order);
            return order;
        }

        public void Save(Order order)
        {
            _orders[order.Id] = order;
        }
    }
}
