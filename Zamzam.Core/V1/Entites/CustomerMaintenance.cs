using Dream.Domain.V1.Common;
using Dream.Domain.V1.Types;

namespace Dream.Domain.V1.Entites;

public class CustomerMaintenance : BaseAuditableEntity
{
    public Guid MaintenanceId { get; set; }
    public CandleType CandelType { get; set; }
    public DateTime LastDate { get; set; }
    public DateTime NextDate { get; set; }
    public virtual Maintenance? Maintenance { get; set; }

}

