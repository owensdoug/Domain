using System;
using System.Collections.Generic;
using System.Linq;
using MyApp.Domain.Common;
using MyApp.Domain.Events;

namespace MyApp.Domain.Sample
{
    public class Order : AggregateRoot
    {
        private readonly List<OrderItem> _items = new();
        public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
        public DateTimeOffset CreatedAt { get; private set; }

        protected Order() { }

        public Order(Guid id) : base(id)
        {
            CreatedAt = DateTimeOffset.UtcNow;
            AddDomainEvent(new OrderCreatedDomainEvent(Id));
        }

        public void AddItem(OrderItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));
            if (item.Quantity <= 0) throw new ArgumentException("Quantity must be > 0", nameof(item));
            if (item.UnitPrice < 0) throw new ArgumentException("UnitPrice must be >= 0", nameof(item));

            _items.Add(item);
            AddDomainEvent(new OrderItemAddedDomainEvent(Id, item.ProductId, item.Quantity));
        }

        public decimal Total => _items.Sum(i => i.Total);
    }

    public sealed class OrderCreatedDomainEvent : DomainEventBase
    {
        public Guid OrderId { get; }
        public OrderCreatedDomainEvent(Guid orderId) => OrderId = orderId;
    }

    public sealed class OrderItemAddedDomainEvent : DomainEventBase
    {
        public Guid OrderId { get; }
        public Guid ProductId { get; }
        public int Quantity { get; }

        public OrderItemAddedDomainEvent(Guid orderId, Guid productId, int quantity)
        {
            OrderId = orderId;
            ProductId = productId;
            Quantity = quantity;
        }
    }
}
