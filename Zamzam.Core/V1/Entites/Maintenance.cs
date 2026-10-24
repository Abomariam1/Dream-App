using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;

public class Maintenance: BaseAuditableEntity
{
    public int OrderId { get; set; }
    public Guid OrderGuid { get; set; }
    public int CustomerId { get; set; }
    public Guid CustomerGuid { get; set; }
    public int ItemId { get; set; }
    public Guid ItemGuid { get; set; }
    public virtual OrderDetail? OrderDetails { get; set; }
    public virtual Customer? Customer { get; set; }
    public virtual Item? Item { get; set; }
    public virtual ICollection<MaintenanceDetail>? MaintenanceDetails { get; set; }
    public virtual ICollection<CustomerMaintenance>? CustomerMaintenances { get; set; }

}
