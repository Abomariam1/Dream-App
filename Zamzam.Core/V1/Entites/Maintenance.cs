using Dream.Domain.V1.Common;

namespace Dream.Domain.V1.Entites;

public class Maintenance : BaseAuditableEntity
{
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ProductId { get; set; }
    public virtual OrderDetail? OrderDetails { get; set; }
    public virtual Customer? Customer { get; set; }
    public virtual Product? Product { get; set; }
    public virtual ICollection<MaintenanceDetail>? MaintenanceDetails { get; set; }
    public virtual ICollection<CustomerMaintenance>? CustomerMaintenances { get; set; }

}
