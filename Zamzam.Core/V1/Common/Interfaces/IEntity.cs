namespace Zamzam.Domain.V1.Common.Interfaces;

public interface IEntity
{
    public int Id { get; }
    public bool IsDeleted { get; }
}
