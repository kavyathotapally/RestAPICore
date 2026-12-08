using Microsoft.Extensions.DependencyInjection;
using Providers.Common;
using Providers.Interfaces;
using System.Reflection;

namespace Providers.Factory
{
    public class ProviderFactory : IProviderFactory
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Dictionary<(int ProviderId, Type InterfaceType), Type> _providers;

        public ProviderFactory(IServiceProvider serviceProvider, IEnumerable<Type> adapterTypes)
        {
            _serviceProvider = serviceProvider;

            _providers = new();

            foreach (var type in adapterTypes)
            {
                // Validate adapter class
                if (!type.IsClass || type.IsAbstract)
                    continue;

                var attribute = type.GetCustomAttribute<ProviderAttribute>();

                if (attribute == null)
                    continue;

                // Get supported provider interfaces
                var interfaces = type.GetInterfaces()
                    .Where(i =>
                        i == typeof(ISeatLayout) || i == typeof(IFareDetails)
                    );

                foreach (var interfaceType in interfaces)
                {
                    var key = (attribute.ProviderId, interfaceType);

                    if (!_providers.TryAdd(key, type))
                    {
                        throw new InvalidOperationException(
                            $"Duplicate provider registration. " +
                            $"ProviderId: {attribute.ProviderId}, " +
                            $"Interface: {interfaceType.Name}");
                    }
                }
            }
        }

        public TProvider? GetProvider<TProvider>(int providerId)
            where TProvider : class
        {
            var key = (providerId, typeof(TProvider));

            if (!_providers.TryGetValue(key, out var implementationType))
            {
                return null;
            }

            return (TProvider)_serviceProvider.GetRequiredService(implementationType);
        }
    }
}
