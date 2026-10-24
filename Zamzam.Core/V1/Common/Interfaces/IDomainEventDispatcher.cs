using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Common.Interfaces;

public interface IDomainEventDispatcher
{
    Task DispatchAndClearEvents(IEnumerable<BaseEntity> entitiesWithEvents);
}
