namespace Dream.Domain.V1.Common.Interfaces;

public interface IAuditableEntity
{
    Guid? CreatedBy { get; set; }
    DateTime? CreatedDate { get; set; }
    Guid? UpdatedBy { get; set; }
    DateTime? UpdatedDate { get; set; }
}
