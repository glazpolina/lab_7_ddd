using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem.Application
{
    public class PayOrderUseCase
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IPaymentGateway _paymentGateway;

        public PayOrderUseCase(IOrderRepository orderRepository, IPaymentGateway paymentGateway)
        {
            _orderRepository = orderRepository;
            _paymentGateway = paymentGateway;
        }

        public PaymentResult Execute(Guid orderId)
        {
            try
            {
                // 1. Загружаем заказ
                var order = _orderRepository.GetById(orderId);
                if (order == null) return PaymentResult.Failure(orderId, "Order not found");

                // 2. Оплачиваем в домене
                order.Pay();

                // 3. Вызываем платежный шлюз
                var paymentSuccess = _paymentGateway.Charge(orderId, order.TotalAmount);
                if (!paymentSuccess) return PaymentResult.Failure(orderId, "Payment failed");

                // 4. Сохраняем заказ
                _orderRepository.Save(order);

                // 5. Возвращаем результат
                return PaymentResult.Success(orderId, order.TotalAmount.Amount);
            }
            catch (InvalidOperationException ex)
            {
                return PaymentResult.Failure(orderId, ex.Message);
            }
            catch (Exception ex)
            {
                return PaymentResult.Failure(orderId, $"Payment error: {ex.Message}");
            }
        }
    }
}
