using MediatR;
using Dream.Domain.V2.Common.Interfaces;

namespace Dream.Domain.V2.Common;

public class DomainEventDispatcher(IMediator mediator): IDomainEventDispatcher
{
    public async Task DispatchAndClearEvents(IEnumerable<BaseEntity> entitiesWithEvents)
    {
        foreach(BaseEntity entity in entitiesWithEvents)
        {
            BaseEvent[]? events = [.. entity.DomainEvents];
            entity.ClearDomainEvents();
            foreach(BaseEvent domainEvent in events)
            {
                await mediator.Publish(domainEvent).ConfigureAwait(false);
            }
        }
    }
}
