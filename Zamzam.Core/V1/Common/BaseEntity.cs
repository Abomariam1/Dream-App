using System.ComponentModel.DataAnnotations.Schema;
using Zamzam.Domain.V1.Common.Interfaces;

namespace Zamzam.Domain.V1.Common;

public abstract class BaseEntity : IEntity
{
    private readonly List<BaseEvent> _domainEvents = [];
    public int Id { get; set; }
    public Guid EntityId { get; set; }
    public bool IsDeleted { get; set; }
    [NotMapped]
    public IReadOnlyCollection<BaseEvent> DomainEvents => _domainEvents.AsReadOnly();

    // Domain event methods
    public void AddDomainEvent(BaseEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void RemoveDomainEvent(BaseEvent domainEvent) => _domainEvents.Remove(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();
}
