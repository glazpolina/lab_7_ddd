using PaymentSystem.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem.Application
{
    public interface IOrderRepository
    {
        Order? GetById(Guid orderId);
        void Save(Order order);
    }
}
