using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using MyApp.Domain.Common;
using MyApp.Domain.Events;
using MyApp.Domain.Sample;

namespace MyApp.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        private readonly IDomainEventDispatcher? _dispatcher;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IDomainEventDispatcher? dispatcher = null)
            : base(options)
        {
            _dispatcher = dispatcher;
        }

        public DbSet<Order> Orders => Set<Order>();

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            if (_dispatcher != null)
            {
                var aggregates = ChangeTracker
                    .Entries<AggregateRoot>()
                    .Select(e => e.Entity)
                    .Where(a => a.DomainEvents != null && a.DomainEvents.Any())
                    .ToList();

                var domainEvents = aggregates.SelectMany(a => a.DomainEvents).ToList();

                if (domainEvents.Any())
                {
                    await _dispatcher.DispatchAsync(domainEvents).ConfigureAwait(false);
                    aggregates.ForEach(a => a.ClearDomainEvents());
                }
            }

            return result;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>(b =>
            {
                b.ToTable("Orders");
                b.HasKey(o => o.Id);
                b.Property(o => o.CreatedAt).IsRequired();

                b.OwnsMany<OrderItem>("_items", a =>
                {
                    a.WithOwner().HasForeignKey("OrderId");
                    a.Property<Guid>("Id");
                    a.HasKey("Id");
                    a.Property<Guid>("ProductId").IsRequired();
                    a.Property<int>("Quantity").IsRequired();
                    a.Property<decimal>("UnitPrice").HasColumnType("decimal(18,2)");
                    a.ToTable("OrderItems");
                    var nav = b.Metadata.FindNavigation("_items");
                    if (nav != null) nav.SetPropertyAccessMode(PropertyAccessMode.Field);
                });
            });
        }
    }
}
