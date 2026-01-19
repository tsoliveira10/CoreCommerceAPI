using CoreCommerce.Domain.Common;

namespace CoreCommerce.Domain.Products
{
    public sealed class Product : Entity
    {
        public string Name { get; private set; }
        public decimal Price { get; private set; }

        private Product() { }

        public Product(string name, decimal price)
        {
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name is required.") : name.Trim();
            Price = price <= 0 ? throw new ArgumentException("Price must be greater than 0.") : price;
        }
    }
}
