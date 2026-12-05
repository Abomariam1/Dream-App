namespace Zamzam.Seeding.Models.Orders;

public class OrderDetailsModel
{
    public int OrderId { get; set; }
    public Guid EntityId { get; set; }
    public Guid OrderGuid { get; set; }
    public Guid ItemGuid { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public decimal Payed { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal NetPrice { get; set; }

}
