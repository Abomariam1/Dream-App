namespace Zamzam.Seeding.Models.Orders;

public class PurchasesModel : OrderModel
{
    public int Id { get; set; }
    public int InvoiceNumber { get; set; }
    public Guid SupplierGuid { get; set; }

}
