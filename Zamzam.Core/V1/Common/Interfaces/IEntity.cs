namespace Dream.Domain.V1.Common.Interfaces;

public interface IEntity
{
    public Guid Id { get; }
    public bool IsDeleted { get; }
}
