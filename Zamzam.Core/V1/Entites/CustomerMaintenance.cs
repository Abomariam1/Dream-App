using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Domain.V1.Entites;
public class CustomerMaintenance: BaseAuditableEntity
{
    public int MaintenanceId { get; set; }
    public Guid MaintenanceGuid { get; set; }
    public CandleType CandelType { get; set; }
    public DateTime LastDate { get; set; }
    public DateTime NextDate { get; set; }
    public virtual Maintenance? Maintenance { get; set; }

}

