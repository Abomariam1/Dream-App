using Zamzam.Application.DTOs.V1;
using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Application.Features.V1.Builders;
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
    public int[]? SalesTeam { get; set; }
    public int EmployeeId { get; set; }
    public ICollection<OrderDetailsDto>? OrderDetails { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }

}
