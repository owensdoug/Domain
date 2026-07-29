using System;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using MyApp.Domain.Events;
using MyApp.Infrastructure.Messaging;
using MyApp.Infrastructure.Persistence;

namespace MyApp.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMyAppInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration,
            string? migrationsAssembly = null,
            params Type[] markerTypes)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));

            services.AddMyAppPersistence(configuration, migrationsAssembly);

            var assemblies = (markerTypes != null && markerTypes.Length > 0)
                ? markerTypes.Select(t => t.Assembly).Distinct().ToArray()
                : new[]
                {
                    typeof(MediatRDomainEventDispatcher).Assembly,
                    typeof(MyApp.Domain.Sample.Order).Assembly
                };

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(assemblies));

            services.AddScoped<IDomainEventDispatcher, MediatRDomainEventDispatcher>();

            return services;
        }
    }
}
