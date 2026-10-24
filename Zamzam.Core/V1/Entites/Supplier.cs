using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;

public class Supplier : BaseAuditableEntity
{
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public decimal Balance { get; set; }
    public virtual ICollection<PurchaseOrder>? PurchaseOrders { get; set; }
    public virtual ICollection<SupplierOperations>? SupplierOperations { get; set; }
    public virtual ICollection<ReturnPurchaseOrder>? ReturnPurchaseOrders { get; set; }
}
