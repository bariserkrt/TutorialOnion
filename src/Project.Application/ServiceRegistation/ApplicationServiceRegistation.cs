using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Project.Application.Interfaces.Service;
using Project.Application.Interfaces.Services;
using Project.Application.Services;
using System.Reflection;


namespace Project.Application.ServiceRegistation
{
    public static class ApplicationServiceRegistation
    {
        public static void AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IProductService, ProductService>();        
            services.AddScoped<ICategoryService,CategoryService>();
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
