namespace ZamzamUiCompact.Models;

public class ReturnSaleModel : Model
{
    public int CustomerId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public int InvoiceType { get; set; } // Cash || Installment
    public string ResonForReturn { get; set; } = string.Empty;
    public int ContractId { get; set; }
    public int EmployeeId { get; set; }
    public List<OrderDetailsModel>? OrderDetails { get; set; }
    public string? CreatedBy { get; set; }

}
