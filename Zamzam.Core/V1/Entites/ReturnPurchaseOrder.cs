namespace Zamzam.Domain.V1.Entites;

public class ReturnPurchaseOrder : Order
{
    public int PurchaseId { get; set; }
    public Guid PurchaseGuid { get; set; }
    public int SupplierId { get; set; }
    public Guid SupplierGuid { get; set; }
    public int InvoiceNumber { get; set; }
    public string ReasonForReturn { get; set; } = string.Empty;
    public virtual PurchaseOrder? Purchase { get; set; }
    public virtual Supplier? Supplier { get; set; }
}
