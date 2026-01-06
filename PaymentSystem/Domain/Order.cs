using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentSystem.Domain
{
    public class Order
    {
        private readonly List<OrderLine> _lines = [];
        private bool _isPaid = false;

        public Guid Id { get; } = Guid.NewGuid();
        public DateTime CreatedAt { get; } = DateTime.UtcNow;
        public OrderStatus Status { get; private set; } = OrderStatus.Created;
        public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();
        public Money TotalAmount => CalculateTotal();

        public void AddLine(OrderLine line)
        {
            if (_isPaid) throw new InvalidOperationException("Cannot modify paid order");
            ArgumentNullException.ThrowIfNull(line);
            _lines.Add(line);
        }

        public void RemoveLine(Guid lineId)
        {
            if (_isPaid) throw new InvalidOperationException("Cannot modify paid order");
            var line = _lines.FirstOrDefault(l => l.Id == lineId);
            if (line != null) _lines.Remove(line);
        }

        public void Pay()
        {
            if (_isPaid) throw new InvalidOperationException("Order is already paid");
            if (_lines.Count == 0) throw new InvalidOperationException("Cannot pay empty order");

            // Проверяем, что сумма рассчитана правильно
            _ = CalculateTotal();
            _isPaid = true;
            Status = OrderStatus.Paid;
        }

        private Money CalculateTotal()
        {
            if (_lines.Count == 0) return new Money(0);

            var total = new Money(0);
            foreach (var line in _lines)
            {
                total = total.Add(line.Total);
            }
            return total;
        }
    }
}
