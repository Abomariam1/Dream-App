using Dream.Application.DTOs.V1.Customers;
using Dream.Application.DTOs.V1.Lite;

namespace Dream.Application.DTOs.V1;

public class SaleResponse : DtoBase
{
    public Guid OrderId { get; set; }
    public CustomerLiteDto? CustomerLite { get; set; }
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
    public EmployeeLiteDto EmployeeLite { get; set; } = new();
    public List<OrderDetailsDto>? OrderDetails { get; set; }
    public List<SalesTeamDto>? SalesTeam { get; set; }
}
