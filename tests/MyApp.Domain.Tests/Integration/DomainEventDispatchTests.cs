using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MyApp.Domain.Events;
using MyApp.Domain.Sample;
using MyApp.Infrastructure.Messaging;
using MyApp.Infrastructure.Persistence;
using Xunit;

namespace MyApp.Domain.Tests.Integration
{
    public class TestEventCollector
    {
        public System.Collections.Concurrent.ConcurrentBag<MyApp.Domain.Events.IDomainEvent> Events { get; } = new();
    }

    public class CaptureHandler<TDomainEvent> : INotificationHandler<DomainEventNotification<TDomainEvent>>
        where TDomainEvent : MyApp.Domain.Events.IDomainEvent
    {
        private readonly TestEventCollector _collector;

        public CaptureHandler(TestEventCollector collector) => _collector = collector;

        public Task Handle(DomainEventNotification<TDomainEvent> notification, CancellationToken cancellationToken)
        {
            _collector.Events.Add(notification.DomainEvent);
            return Task.CompletedTask;
        }
    }

    public class DomainEventDispatchTests
    {
        private ServiceProvider BuildServiceProvider()
        {
            var services = new ServiceCollection();

            services.AddDbContext<ApplicationDbContext>(opts =>
                opts.UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()));

            services.AddMediatR(typeof(MediatRDomainEventDispatcher).Assembly);
            services.AddScoped<IDomainEventDispatcher, MediatRDomainEventDispatcher>();

            services.AddScoped(typeof(EfRepository<>));

            services.AddSingleton<TestEventCollector>();

            services.AddScoped(typeof(INotificationHandler<DomainEventNotification<OrderCreatedDomainEvent>>),
                typeof(CaptureHandler<OrderCreatedDomainEvent>));
            services.AddScoped(typeof(INotificationHandler<DomainEventNotification<OrderItemAddedDomainEvent>>),
                typeof(CaptureHandler<OrderItemAddedDomainEvent>));

            return services.BuildServiceProvider();
        }

        [Fact]
        public async Task SaveChangesAsync_Dispatches_OrderCreated_Event()
        {
            using var provider = BuildServiceProvider();
            using var scope = provider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var collector = scope.ServiceProvider.GetRequiredService<TestEventCollector>();

            var order = new Order(Guid.NewGuid());
            await db.Orders.AddAsync(order);
            await db.SaveChangesAsync();

            collector.Events.Should().ContainSingle(e => e is OrderCreatedDomainEvent);
        }

        [Fact]
        public async Task SaveChangesAsync_Dispatches_OrderItemAdded_Event()
        {
            using var provider = BuildServiceProvider();
            using var scope = provider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var collector = scope.ServiceProvider.GetRequiredService<TestEventCollector>();

            var order = new Order(Guid.NewGuid());
            await db.Orders.AddAsync(order);
            await db.SaveChangesAsync();

            order.AddItem(new OrderItem(Guid.NewGuid(), 2, 9.99m));
            await db.SaveChangesAsync();

            collector.Events.Should().Contain(e => e is OrderItemAddedDomainEvent);
        }
    }
}
