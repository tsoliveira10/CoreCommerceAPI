using CoreCommerce.Application.Orders;
using CoreCommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoreCommerce.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connection = configuration.GetConnectionString("Postgres") ?? throw new InvalidOperationException("Missing connection string: Postgres");

            services.AddDbContext<CoreCommerceDbContext>(opt => opt.UseNpgsql(connection));

            services.AddScoped<ICoreCommerceDb>(sp => sp.GetRequiredService<CoreCommerceDbContext>());

            return services;
        }
    }
}
