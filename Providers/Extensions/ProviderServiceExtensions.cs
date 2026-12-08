using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Providers.Factory;
using Providers.Integration;
using Providers.Interfaces;

namespace Providers.Extensions
{
    public static class ProviderServiceExtensions
    {
        public static IServiceCollection AddProviderServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Services
            services.AddScoped<Integration.Abhibus4.Adapter>(); // Register the Abhibus4 adapter
            services.AddScoped<Integration.Bitla.Adapter>(); // Register the Bitla adapter

            services.AddScoped<IProviderFactory>(sp => new ProviderFactory(sp, new[] {
                typeof(Integration.Abhibus4.Adapter), // Register the Abhibus4 adapter in the factory
                typeof(Integration.Bitla.Adapter) // Register the Bitla adapter in the factory
            }));

            return services;
        }
    }
}
