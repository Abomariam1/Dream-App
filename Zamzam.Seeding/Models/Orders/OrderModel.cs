namespace Zamzam.Seeding.Models.Orders;

public class OrderModel
{
    public int Id { get; set; }
    public Guid EntityId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; }
    public decimal TotalRemaining { get; set; }
    public string OrderType { get; set; }
    public string InvoiceType { get; set; }
    public Guid EmployeeGuid { get; set; }
    public List<OrderDetailsModel>? Details { get; set; }

}
