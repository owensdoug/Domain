using System.Collections.Generic;

namespace MyApp.Domain.Events
{
    public interface IDomainEventDispatcher
    {
        System.Threading.Tasks.Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents);
    }
}
