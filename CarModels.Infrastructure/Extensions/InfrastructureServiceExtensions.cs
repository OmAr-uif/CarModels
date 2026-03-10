using CarModels.Domain.Interfaces;
using CarModels.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CarModels.Infrastructure.Extensions
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddHttpClient("CarApi");
            services.AddScoped<ICarService, CarService>();
            return services;
        }
    }
}