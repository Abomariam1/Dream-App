using System.ComponentModel.DataAnnotations.Schema;
using Zamzam.Domain.V2.Common.Interfaces;

namespace Zamzam.Domain.V2.Common;

public abstract class BaseEntity : IEntity
{
    private readonly List<BaseEvent> _domainEvents = [];
    public Guid Id { get; private set; }
    protected BaseEntity() => Id = Guid.CreateVersion7();

    protected BaseEntity(Guid id) => Id = id;
    public bool IsDeleted { get; set; }
    [NotMapped]
    public IReadOnlyCollection<BaseEvent> DomainEvents => _domainEvents.AsReadOnly();

    public void AddDomainEvent(BaseEvent domainEvent) => _domainEvents.Add(domainEvent);
    public void RemoveDomainEvent(BaseEvent domainEvent) => _domainEvents.Remove(domainEvent);
    public void ClearDomainEvents() => _domainEvents.Clear();


    public override bool Equals(object? obj)
    {
        if(obj is not BaseEntity other) return false;
        if(ReferenceEquals(this, other)) return true;
        if(GetType() != other.GetType()) return false;
        return Id == other.Id;
    }

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(BaseEntity? left, BaseEntity? right)
    {
        if(left is null && right is null) return true;
        if(left is null || right is null) return false;
        return left.Equals(right);
    }

    public static bool operator !=(BaseEntity? left, BaseEntity? right) => !(left == right);
}
