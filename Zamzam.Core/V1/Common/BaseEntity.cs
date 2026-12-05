using Dream.Domain.V1.Common.Interfaces;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dream.Domain.V1.Common;

public abstract class BaseEntity : IEntity
{
    private readonly List<BaseEvent> _domainEvents = [];
    public Guid Id { get; set; }
    public bool IsDeleted { get; set; }
    [NotMapped]
    public IReadOnlyCollection<BaseEvent> DomainEvents => _domainEvents.AsReadOnly();

    // Domain event methods
    public void AddDomainEvent(BaseEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void RemoveDomainEvent(BaseEvent domainEvent) => _domainEvents.Remove(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();
}
