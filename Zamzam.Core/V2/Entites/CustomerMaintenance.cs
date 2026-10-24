using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Types;

namespace Zamzam.Domain.V2.Entites;
public class CustomerMaintenance: BaseAuditableEntity
{
    public Guid MaintenanceId { get; set; }
    public CandleType CandelType { get; set; }
    public DateTime LastDate { get; set; }
    public DateTime NextDate { get; set; }
    public virtual Maintenance? Maintenance { get; set; }

}

