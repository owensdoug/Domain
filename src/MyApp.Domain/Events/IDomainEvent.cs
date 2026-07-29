using System;

namespace MyApp.Domain.Events
{
    // Marker + OccurredOn for domain events
    public interface IDomainEvent
    {
        DateTimeOffset OccurredOn { get; }
    }
}
