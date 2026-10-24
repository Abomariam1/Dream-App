namespace Zamzam.Domain.V2.Common.Interfaces;
/// <summary>
/// Defines properties for tracking the creation and modification metadata of an entity, including user identifiers and
/// timestamps.
/// </summary>
/// <remarks>Implement this interface to enable auditing features such as recording who created or last updated an
/// entity and when these actions occurred. This is commonly used in data models to support change tracking and
/// compliance requirements.</remarks>
public interface IAuditableEntity
{
    Guid? CreatedBy { get; set; }
    DateTime? CreatedDate { get; set; }
    Guid? UpdatedBy { get; set; }
    DateTime? UpdatedDate { get; set; }
}
