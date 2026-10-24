namespace Zamzam.Domain.V2.Entites;

public class ReturnPurchaseOrder : Order
{
    public Guid PurchaseId { get; set; }
    public Guid SupplierId { get; set; }
    public int InvoiceNumber { get; set; }
    public string ReasonForReturn { get; set; } = string.Empty;
    public virtual PurchaseOrder? Purchase { get; set; }
    public virtual Supplier? Supplier { get; set; }
}
