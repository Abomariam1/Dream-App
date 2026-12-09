using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models;

public class ReturnPurchaseModel : Model
{
    public Guid PurchaseId { get; set; }
    public int SuppInvID { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public int InvoiceType { get; set; }
    public string ResonForReturn { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public Guid SupplierId { get; set; }
    public List<OrderDetailsModel>? Details { get; set; }
    public string? CreatedBy { get; set; }
}
