using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Project.Application.Interfaces.Repository;
using Project.Application.Interfaces.Services;
using Project.Infastructure.Context;
using Project.Infastructure.Repositories;

namespace Project.Infastructure.ServiceRegistation
{
    public static class InfastructureServiceRegistation
    {
        public static void AddInfastructureServices(this IServiceCollection services,IConfiguration configuration)
        {
            services.AddDbContext<OnionDbContext>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
        }
    }
}
