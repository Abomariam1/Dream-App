namespace ZamzamUiCompact.Models.Requests;
public class SaleOrderUpdateRequest
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; } = DateTime.Now.Date;
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public int EmployeeId { get; set; }
    public ICollection<OrderDetailsModel>? OrderDetails { get; set; }
    public string? UpdatedBy { get; set; }

}
