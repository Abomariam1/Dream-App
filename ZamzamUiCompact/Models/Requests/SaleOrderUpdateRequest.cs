namespace ZamzamUiCompact.Models.Requests;

public class SaleOrderUpdateRequest
{
    public Guid OrderId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now.Date;
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public Guid EmployeeId { get; set; }
    public ICollection<OrderDetailsModel>? OrderDetails { get; set; }
    public Guid? UpdatedBy { get; set; }

}
