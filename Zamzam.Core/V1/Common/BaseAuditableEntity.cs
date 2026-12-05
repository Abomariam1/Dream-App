using Dream.Domain.V1.Common.Interfaces;

namespace Dream.Domain.V1.Common;

public abstract class BaseAuditableEntity : BaseEntity, IAuditableEntity
{
    public Guid? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
    public Guid? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;
}
