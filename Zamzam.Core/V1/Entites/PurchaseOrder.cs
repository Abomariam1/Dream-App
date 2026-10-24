namespace Zamzam.Domain.V1.Entites;

public class PurchaseOrder : Order
{
    public int InvoiceNumber { get; set; }
    public bool IsReturned { get; set; } = false;
    public int SupplierId { get; set; }
    public Guid SupplierGuid { get; set; }
    public virtual Supplier? Supplier { get; set; }
    public virtual ICollection<SupplierOperations>? SupplierOperations { get; set; }
    public virtual ICollection<ReturnPurchaseOrder>? ReturnPurchaseOrders { get; set; }
}
