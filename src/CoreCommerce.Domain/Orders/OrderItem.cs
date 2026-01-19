using CoreCommerce.Domain.Common;
using CoreCommerce.Domain.Products;

namespace CoreCommerce.Domain.Orders
{
    public sealed class OrderItem : Entity
    {
        public Guid ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }

        public Product Product { get; private set; }

        private OrderItem() { }

        public OrderItem(Guid productId, int quantity, decimal unitPrice)
        {
            ProductId = productId != Guid.Empty ? productId : throw new ArgumentException("ProductId is required.");
            Quantity = quantity > 0 ? quantity : throw new ArgumentException("Quantity must be greater than 0.");
            UnitPrice = unitPrice > 0 ? unitPrice : throw new ArgumentException("UnitPrice must be greater than 0.");
        }

        public decimal Total() => Quantity * UnitPrice;
    }
}
