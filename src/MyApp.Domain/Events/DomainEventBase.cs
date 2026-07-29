using System;

namespace MyApp.Domain.Events
{
    public abstract class DomainEventBase : IDomainEvent
    {
        public DateTimeOffset OccurredOn { get; } = DateTimeOffset.UtcNow;
    }
}
