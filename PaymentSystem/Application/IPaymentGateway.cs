using PaymentSystem.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem.Application
{
    public interface IPaymentGateway
    {
        bool Charge(Guid orderId, Money amount);
    }
}
