using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PaymentSystem.Application;
using PaymentSystem.Domain;
using PaymentSystem.Infrastructure;
using Xunit;

namespace PaymentSystem.Tests
{
    
    public class PayOrderUseCaseTests
    {
        [Fact]
        public void Execute_ValidOrder_PaymentSuccessful()
        {
            // Arrange
            var repository = new InMemoryOrderRepository();
            var gateway = new FakePaymentGateway();
            var useCase = new PayOrderUseCase(repository, gateway);

            var order = new Order();
            order.AddLine(new OrderLine("Product", 2, new Money(100)));
            repository.Save(order);

            // Act
            var result = useCase.Execute(order.Id);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(200, result.Amount);
        }

        [Fact]
        public void Execute_EmptyOrder_PaymentFails()
        {
            // Arrange
            var repository = new InMemoryOrderRepository();
            var gateway = new FakePaymentGateway();
            var useCase = new PayOrderUseCase(repository, gateway);

            var order = new Order();
            repository.Save(order);

            // Act
            var result = useCase.Execute(order.Id);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Contains("empty", result.ErrorMessage);
        }

        [Fact]
        public void Execute_AlreadyPaidOrder_PaymentFails()
        {
            // Arrange
            var repository = new InMemoryOrderRepository();
            var gateway = new FakePaymentGateway();
            var useCase = new PayOrderUseCase(repository, gateway);

            var order = new Order();
            order.AddLine(new OrderLine("Product", 1, new Money(100)));
            order.Pay(); // Уже оплачен
            repository.Save(order);

            // Act
            var result = useCase.Execute(order.Id);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Contains("already", result.ErrorMessage);
        }

        [Fact]
        public void AddLine_AfterPayment_ThrowsException()
        {
            // Arrange
            var order = new Order();
            order.AddLine(new OrderLine("Product", 1, new Money(100)));
            order.Pay();

            // Act & Assert
            Assert.Throws<InvalidOperationException>(
                () => order.AddLine(new OrderLine("Another", 1, new Money(50)))
            );
        }

        [Fact]
        public void TotalAmount_CalculatedCorrectly()
        {
            // Arrange
            var order = new Order();

            // Act
            order.AddLine(new OrderLine("A", 2, new Money(100)));
            order.AddLine(new OrderLine("B", 3, new Money(50)));

            // Assert
            Assert.Equal(350, order.TotalAmount.Amount);
        }
    }
}
