using CoreCommerce.Domain.Customers;
using CoreCommerce.Domain.Orders;
using CoreCommerce.Domain.Products;

namespace CoreCommerce.Application.Orders
{
    public interface ICoreCommerceDb
    {
        IQueryable<Customer> Customers { get; }
        IQueryable<Product> Products { get; }
        IQueryable<Order> Orders { get; }

        Task AddOrderAsync(Order order, CancellationToken ct);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
