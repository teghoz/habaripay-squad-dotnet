using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using squad_dotnet.API;
using squad_dotnet.ViewModels.Config;

namespace squad_dotnet.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddSquad(this IServiceCollection services, Action<SquadConfig> configure)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));
            if (configure == null)
                throw new ArgumentNullException(nameof(configure));

            var config = new SquadConfig();
            configure(config);

            services.TryAddSingleton(config);
            services.TryAddScoped<ISquadClient, SquadClient>();

            return services;
        }

        public static IServiceCollection AddSquad(this IServiceCollection services, SquadConfig config)
        {
            if (services == null)
                throw new ArgumentNullException(nameof(services));
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            services.TryAddSingleton(config);
            services.TryAddScoped<ISquadClient, SquadClient>();

            return services;
        }
    }
}