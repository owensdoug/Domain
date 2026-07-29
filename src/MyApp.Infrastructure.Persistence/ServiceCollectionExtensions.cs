using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Domain.Events;
using MyApp.Infrastructure.Messaging;

namespace MyApp.Infrastructure.Persistence
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMyAppPersistence(this IServiceCollection services, IConfiguration configuration, string? migrationsAssembly = null)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));

            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(connectionString, sql =>
                {
                    if (!string.IsNullOrEmpty(migrationsAssembly)) sql.MigrationsAssembly(migrationsAssembly);
                });
            });

            services.AddScoped(typeof(EfRepository<>));
            services.AddScoped<IDomainEventDispatcher, MediatRDomainEventDispatcher>();

            return services;
        }
    }
}
