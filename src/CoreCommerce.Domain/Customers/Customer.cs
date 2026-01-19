using CoreCommerce.Domain.Common;

namespace CoreCommerce.Domain.Customers
{
    public sealed class Customer : Entity
    {
        public string Name { get; private set; }
        public string Email { get; private set; }

        private Customer() { }

        public Customer(string name, string email)
        {
            Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name is required.") : name.Trim();
            Email = string.IsNullOrWhiteSpace(email) ? throw new ArgumentException("Email is required.") : email.Trim();
        }
    }
}
