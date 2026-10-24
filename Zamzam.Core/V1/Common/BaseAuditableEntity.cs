using System.ComponentModel.DataAnnotations;
using Zamzam.Domain.V1.Common.Interfaces;

namespace Zamzam.Domain.V1.Common;

public abstract class BaseAuditableEntity : BaseEntity, IAuditableEntity
{
    [MaxLength(100)]
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; } = DateTime.Now;
    [MaxLength(100)]
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; } = DateTime.Now;
}
