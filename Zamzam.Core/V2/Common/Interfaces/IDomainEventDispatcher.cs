namespace Zamzam.Domain.V2.Common.Interfaces;
/// <summary>
/// Defines a contract for dispatching domain events and clearing them from the specified entities.
/// </summary>
/// <remarks>Implementations of this interface are responsible for processing all domain events associated with
/// the provided entities and ensuring that the events are cleared after dispatch. This is typically used in
/// domain-driven design to handle side effects or notifications resulting from changes to aggregate roots.</remarks>
public interface IDomainEventDispatcher
{
    Task DispatchAndClearEvents(IEnumerable<BaseEntity> entitiesWithEvents);
}
