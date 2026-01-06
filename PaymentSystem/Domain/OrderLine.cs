using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem.Domain
{
    public class OrderLine
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string ProductName { get; }
        public int Quantity { get; private set; }
        public Money Price { get; }
        public Money Total
        {
            get
            {
                return new Money(Price.Amount * Quantity, Price.Currency);
            }
        }

        public OrderLine(string productName, int quantity, Money price)
        {
            ProductName = productName;
            Quantity = quantity;
            Price = price;
        }

        public void UpdateQuantity(int newQuantity)
        {
            if (newQuantity <= 0) throw new ArgumentException("Quantity must be positive");
            Quantity = newQuantity;
        }
    }
}
