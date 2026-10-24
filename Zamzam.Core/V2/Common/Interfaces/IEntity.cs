namespace Zamzam.Domain.V2.Common.Interfaces;
/// <summary>
/// Defines the contract for an entity with a unique identifier and a logical deletion state.
/// </summary>
/// <remarks>Implementing types use the Id property to uniquely identify each entity instance. The IsDeleted
/// property indicates whether the entity has been marked as deleted without being physically removed from storage,
/// which is commonly used for soft-delete scenarios.</remarks>
public interface IEntity
{
    public Guid Id { get; }
    public bool IsDeleted { get; }
}
