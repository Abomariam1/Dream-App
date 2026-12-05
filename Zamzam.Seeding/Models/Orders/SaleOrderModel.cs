namespace Zamzam.Seeding.Models.Orders;

public class SaleOrderModel : OrderModel
{
    public int Id { get; set; }
    public Guid CustomerGuid { get; set; }

}
