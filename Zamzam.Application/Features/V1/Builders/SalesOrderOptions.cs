using Dream.Application.DTOs.V1;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;

namespace Dream.Application.Features.V1.Builders;

public class SalesOrderOptions
{
    public Customer Customer { get; set; } = new();
    public DateTime OrderDate { get; set; } = DateTime.Now.Date;
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public InvoiceType InvoiceType { get; set; } // Cash or Installment
    public decimal InstallmentValue { get; set; }
    public int InstallmentPeriodInMonths { get; set; }
    public DateTime EndOfInstallmentDate { get; set; }
    public Guid[]? SalesTeam { get; set; }
    public Guid EmployeeId { get; set; }
    public ICollection<OrderDetailsDto>? OrderDetails { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }

}
