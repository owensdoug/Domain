using System;
using MyApp.Domain.Common;

namespace MyApp.Domain.Sample
{
    public sealed class OrderItem : ValueObject
    {
        public Guid ProductId { get; }
        public int Quantity { get; }
        public decimal UnitPrice { get; }

        public OrderItem(Guid productId, int quantity, decimal unitPrice)
        {
            ProductId = productId;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }

        protected override System.Collections.Generic.IEnumerable<object?> GetEqualityComponents()
        {
            yield return ProductId;
            yield return Quantity;
            yield return UnitPrice;
        }

        public decimal Total => Quantity * UnitPrice;
    }
}
