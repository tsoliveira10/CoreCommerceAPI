using CoreCommerce.Application.Orders;
using CoreCommerce.Domain.Customers;
using CoreCommerce.Domain.Orders;
using CoreCommerce.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace CoreCommerce.Infrastructure.Persistence
{
    public sealed class CoreCommerceDbContext : DbContext, ICoreCommerceDb
    {
        public CoreCommerceDbContext(DbContextOptions<CoreCommerceDbContext> options) : base(options) { }

        public DbSet<Customer> CustomerSet => Set<Customer>();
        public DbSet<Product> ProductSet => Set<Product>();
        public DbSet<Order> OrderSet => Set<Order>();

        public IQueryable<Customer> Customers => CustomerSet.AsNoTracking();
        public IQueryable<Product> Products => ProductSet.AsNoTracking();
        public IQueryable<Order> Orders => OrderSet.AsNoTracking();

        public async Task AddOrderAsync(Order order, CancellationToken ct) => await OrderSet.AddAsync(order, ct);
        public async Task SaveChangesAsync(CancellationToken ct) => await base.SaveChangesAsync(ct);

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Customer>(cfg =>
            {
                cfg.ToTable("customers");
                cfg.HasKey(x => x.Id);
                cfg.Property(x => x.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
                cfg.Property(x => x.Email).HasColumnName("email").IsRequired().HasMaxLength(200);
            });

            modelBuilder.Entity<Product>(cfg =>
            {
                cfg.ToTable("products");
                cfg.HasKey(x => x.Id);
                cfg.Property(x => x.Name).HasColumnName("name").IsRequired().HasMaxLength(200);
                cfg.Property(x => x.Price).HasColumnName("price").IsRequired().HasPrecision(18, 2);
            });

            modelBuilder.Entity<Order>(cfg =>
            {
                cfg.ToTable("orders");
                cfg.HasKey(x => x.Id);
                cfg.Property(x => x.CustomerId).HasColumnName("customer_id").IsRequired();
                cfg.Property(x => x.Status).HasColumnName("status").IsRequired();
                cfg.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();

                cfg.OwnsMany(x => x.Items, items =>
                {
                    items.ToTable("order_items");
                    items.WithOwner().HasForeignKey("order_id");
                    items.HasKey(x => x.Id);
                    items.Property(x => x.ProductId).HasColumnName("product_id").IsRequired();
                    items.Property(x => x.Quantity).HasColumnName("quantity").IsRequired();
                    items.Property(x => x.UnitPrice).HasColumnName("unit_price").IsRequired().HasPrecision(18, 2);
                });
            });
        }
    }
}
