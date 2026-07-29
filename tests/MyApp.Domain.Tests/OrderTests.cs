using System;
using FluentAssertions;
using MyApp.Domain.Sample;
using Xunit;

namespace MyApp.Domain.Tests
{
    public class OrderTests
    {
        [Fact]
        public void AddItem_NegativeQuantity_Throws()
        {
            var order = new Order(Guid.NewGuid());
            var item = new OrderItem(Guid.NewGuid(), -1, 10m);

            Action act = () => order.AddItem(item);

            act.Should().Throw<ArgumentException>().WithMessage("*Quantity*");
        }

        [Fact]
        public void CreatingOrder_AddsOrderCreatedDomainEvent()
        {
            var id = Guid.NewGuid();
            var order = new Order(id);

            order.DomainEvents.Should().ContainSingle(e => e.GetType() == typeof(OrderCreatedDomainEvent));
        }

        [Fact]
        public void AddItem_AddsDomainEventAndTotalUpdates()
        {
            var order = new Order(Guid.NewGuid());
            var item = new OrderItem(Guid.NewGuid(), 2, 5m);

            order.AddItem(item);

            order.Total.Should().Be(10m);
            order.DomainEvents.Should().ContainSingle(e => e.GetType() == typeof(OrderItemAddedDomainEvent));
        }
    }
}
