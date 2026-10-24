using MediatR;
using Zamzam.Domain.V1.Common.Interfaces;

namespace Zamzam.Domain.V1.Common;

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
