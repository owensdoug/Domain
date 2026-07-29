using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using MyApp.Domain.Events;

namespace MyApp.Infrastructure.Messaging
{
    public class MediatRDomainEventDispatcher : IDomainEventDispatcher
    {
        private readonly IMediator _mediator;
        public MediatRDomainEventDispatcher(IMediator mediator) => _mediator = mediator;

        public async Task DispatchAsync(IEnumerable<MyApp.Domain.Events.IDomainEvent> domainEvents)
        {
            var tasks = domainEvents.Select(e =>
            {
                var genericType = typeof(DomainEventNotification<>).MakeGenericType(e.GetType());
                var notification = Activator.CreateInstance(genericType, e);
                return _mediator.Publish((INotification)notification!);
            });

            await Task.WhenAll(tasks).ConfigureAwait(false);
        }
    }

    public class DomainEventNotification<TDomainEvent> : INotification where TDomainEvent : MyApp.Domain.Events.IDomainEvent
    {
        public TDomainEvent DomainEvent { get; }
        public DomainEventNotification(TDomainEvent domainEvent) => DomainEvent = domainEvent;
    }
}
