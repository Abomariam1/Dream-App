using Dream.Domain.V1.Common;
using Dream.Domain.V1.Types;

namespace Dream.Domain.V1.Entites;

public class SupplierOperations : BaseAuditableEntity
{
    public DateTime OperationDate { get; set; }
    public Guid SupplierId { get; set; }
    public Guid OrderId { get; set; }
    public decimal OldBalance { get; set; } = decimal.Zero;
    public OperationType OperationType { get; set; }
    public decimal Value { get; set; }
    public decimal NewBalance { get; set; } = decimal.Zero;
    public virtual Supplier? Supplier { get; set; }
    public virtual PurchaseOrder? Order { get; set; }

}
