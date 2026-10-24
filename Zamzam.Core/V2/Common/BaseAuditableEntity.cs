using System.ComponentModel.DataAnnotations;
using Zamzam.Domain.V2.Common.Interfaces;

namespace Zamzam.Domain.V2.Common;

public abstract class BaseAuditableEntity : BaseEntity, IAuditableEntity
{
    [MaxLength(100)]
    public Guid? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
    [MaxLength(100)]
    public Guid? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;
}
