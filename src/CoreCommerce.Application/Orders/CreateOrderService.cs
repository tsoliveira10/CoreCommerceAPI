using CoreCommerce.Application.Orders.Dtos;
using CoreCommerce.Domain.Orders;

namespace CoreCommerce.Application.Orders
{
    public sealed class CreateOrderService
    {
        private readonly ICoreCommerceDb _db;

        public CreateOrderService(ICoreCommerceDb db)
        {
            _db = db;
        }

        public async Task<OrderResponse> CreateAsync(CreateOrderRequest request, CancellationToken ct)
        {
            if (request.CustomerId == Guid.Empty) throw new ArgumentException("CustomerId is required.");
            if (request.Items is null || request.Items.Count == 0) throw new ArgumentException("Items are required.");

            var customerExists = _db.Customers.Any(c => c.Id == request.CustomerId);
            if (!customerExists) throw new InvalidOperationException("Customer not found.");

            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
            var products = _db.Products.Where(p => productIds.Contains(p.Id)).ToList();

            if (products.Count != productIds.Count)
                throw new InvalidOperationException("One or more products were not found.");

            var items = new List<OrderItem>();

            foreach (var item in request.Items)
            {
                var product = products.First(p => p.Id == item.ProductId);
                items.Add(new OrderItem(product.Id, item.Quantity, product.Price));
            }

            var order = new Order(request.CustomerId, items);

            await _db.AddOrderAsync(order, ct);
            await _db.SaveChangesAsync(ct);

            return new OrderResponse(
                order.Id,
                order.CustomerId,
                order.Status.ToString(),
                order.TotalAmount(),
                order.CreatedAt,
                order.Items.Select(i => new OrderItemResponse(i.ProductId, i.Quantity, i.UnitPrice, i.Total())).ToList()
            );
        }
    }
}
