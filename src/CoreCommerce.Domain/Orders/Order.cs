using CoreCommerce.Domain.Common;

namespace CoreCommerce.Domain.Orders
{
    public sealed class Order : Entity
    {
        public Guid CustomerId { get; private set; }
        public OrderStatus Status { get; private set; } = OrderStatus.Created;
        public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

        private readonly List<OrderItem> _items = [];
        public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

        private Order() { }

        public Order(Guid customerId, IEnumerable<OrderItem> items)
        {
            if (customerId == Guid.Empty) throw new ArgumentException("CustomerId is required.");

            var list = items?.ToList() ?? throw new ArgumentException("Items are required.");
            if (list.Count == 0) throw new ArgumentException("Order must have at least one item.");

            CustomerId = customerId;
            _items.AddRange(list);
        }

        public decimal TotalAmount() => _items.Sum(i => i.Total());
    }
}
