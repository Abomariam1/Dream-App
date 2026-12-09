using ZamzamUiCompact.Models.Common;
using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.Models.Customers;

public class CustomSaleOrderModel : Model
{
    public Guid OrderId { get; set; }
    public CustomerLiteModel CustomerLite { get; set; } = new CustomerLiteModel();
    public DateTime OrderDate { get; set; } = DateTime.Now.Date;
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public int InvoiceType { get; set; }
    public decimal InstallmentValue { get; set; }
    public int InstallmentPeriodInMonths { get; set; }
    public DateTime EndOfInstallmentDate { get; set; }
    public bool IsReturned { get; set; }
    public EmployeeLiteModel EmployeeLite { get; set; } = new();
    public List<OrderDetailsModel>? OrderDetails { get; set; }
    public List<SalesTeamModel>? SalesTeam { get; set; }

}
