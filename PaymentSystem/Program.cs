using PaymentSystem.Application;
using PaymentSystem.Domain;
using PaymentSystem.Infrastructure;

namespace PaymentSystem
{
    class Program
    {
        private static void Main(string[] args)
        {

            var repository = new InMemoryOrderRepository();
            var paymentGateway = new FakePaymentGateway();
            var payOrderUseCase = new PayOrderUseCase(repository, paymentGateway);

            // Создание и успешная оплата заказа
            Console.WriteLine("\n Создание и оплата заказа:");

            var order1 = new Order();
            order1.AddLine(new OrderLine("Ноутбук", 1, new Money(120000)));
            order1.AddLine(new OrderLine("Мышь", 2, new Money(4000)));
            repository.Save(order1);

            Console.WriteLine($" Создан заказ #{order1.Id}");
            Console.WriteLine($" Товаров: {order1.Lines.Count}");
            Console.WriteLine($" Общая сумма: {order1.TotalAmount}");
            var result1 = payOrderUseCase.Execute(order1.Id);
            DisplayPaymentResult(result1);

            // Попытка оплаты пустого заказа
            Console.WriteLine("\n Попытка оплаты пустого заказа");
            var order2 = new Order(); // Пустой заказ
            repository.Save(order2);
            var result2 = payOrderUseCase.Execute(order2.Id);
            DisplayPaymentResult(result2);

            // Попытка повторной оплаты
            Console.WriteLine("\n Попытка повторной оплаты уже оплаченного заказа");
            var result3 = payOrderUseCase.Execute(order1.Id);
            DisplayPaymentResult(result3);

            // Попытка изменения оплаченного заказа
            Console.WriteLine("\n Попытка изменения оплаченного заказа:");
            try
            {
                // Пытаемся добавить товар в уже оплаченный заказ
                order1.AddLine(new OrderLine("Клавиатура", 1, new Money(80)));
                Console.WriteLine(" Ошибка");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($" {ex.Message}");
            }

            // Расчет суммы заказа
            Console.WriteLine("\n расчет суммы другого заказа");
            var order3 = new Order();
            order3.AddLine(new OrderLine("Книга", 3, new Money(1500.50m)));
            order3.AddLine(new OrderLine("Ручка", 10, new Money(20.30m)));
            Console.WriteLine($"   Товар 1: 3 x 150.50 = {new Money(1500.50m * 3)}");
            Console.WriteLine($"   Товар 2: 10 x 20.30 = {new Money(20.30m * 10)}");
            Console.WriteLine($"   Итого: {order3.TotalAmount}");

        }

        static void DisplayPaymentResult(PaymentResult result)
        {
            if (result.IsSuccess)
            {
                Console.WriteLine($" Успешно! Заказ #{result.OrderId}");
                Console.WriteLine($" Оплачено: {result.Amount} RUB");
            }
            else
            {
                Console.WriteLine($" Ошибка: {result.ErrorMessage}");
            }
        }

    }
}