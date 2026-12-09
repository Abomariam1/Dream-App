using ZamzamUiCompact.Models.Common;
using ZamzamUiCompact.Models.Customers;

namespace ZamzamUiCompact.Models;

public class SaleModel : Model
{
    public Guid? OrderId { get; set; }
    public CustomerModel? Customer { get; set; }
    public required DateTime OrderDate { get; set; } = DateTime.Now;
    public required decimal TotalPrice { get; set; }
    public required decimal TotalDiscount { get; set; }
    public required decimal TotalPayed { get; set; } // اجمالي المدفوع
    public required decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public int InvoiceType { get; set; }
    public decimal InstallmentValue { get; set; } = decimal.Zero;
    public int InstallmentPeriodInMonths { get; set; }
    public DateTime? EndOfInstallmentDate { get; set; } = DateTime.Now.AddMonths(10);
    public Guid EmployeeId { get; set; }
    public List<OrderDetailsModel>? OrderDetails { get; set; }
    public Guid[] SalesTeam { get; set; } = [];
    public Guid? CreatedBy { get; set; }

}
