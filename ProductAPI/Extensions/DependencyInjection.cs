using Microsoft.EntityFrameworkCore;
using ProductAPI.Application.Interfaces;
using ProductAPI.Application.Services;
using ProductAPI.Infrastructure.Data;
using ProductAPI.Infrastructure.Data.UnitOfWork;
//using ProductAPI.Infrastructure.Services;
using ProductAPI.Infrastructure.Data.Repositories;
using ProductAPI.Infrastructure.Identity;

namespace ProductAPI.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection
            AddInfrastructure(
                this IServiceCollection services,
                IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(
                options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IProductService, ProductService>();

            services.AddScoped<IJwtService, JwtService>();

            services.AddScoped<IItemRepository, ItemRepository>();

            return services;
        }
    }
}
