using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.AppServices.Services;
using Microsoft.Extensions.DependencyInjection;


namespace ECommerce.Application
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddAutoMapper(c => { }, typeof(ApplicationServiceRegistration).Assembly);
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IBasketService, BasketService>();
            services.AddScoped<ICacheService, CacheService>();

            return services;
        }
    }
}
