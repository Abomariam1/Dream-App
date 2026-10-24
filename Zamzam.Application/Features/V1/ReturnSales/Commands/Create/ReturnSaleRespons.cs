using Zamzam.Application.DTOs.V1;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Features.V1.ReturnSales.Commands.Create;

public class ReturnSaleRespons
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
    public List<OrderDetailsDto>? OrderDetails { get; set; }
    public string? CreatedBy { get; set; }

    public static explicit operator ReturnSaleRespons(ReturnSaleOrder v)
    {
        return v != null ? new()
        {
            CustomerId = v.CustomerId,
            OrderDate = v.OrderDate,
            TotalPrice = v.TotalPrice,
            TotalDiscount = v.TotalDiscount,
            TotalPayed = v.TotalPayed,
            TotalRemaining = v.TotalRemaining,
            InvoiceType = v.InvoiceType == Domain.V1.Types.InvoiceType.Cash ? 0 : 1,
            ResonForReturn = v.ReasonForReturn,
            ContractId = v.ContractId,
            EmployeeId = v.EmployeeId,
            CreatedBy = v.CreatedBy,
            OrderDetails = [.. v.OrderDetails],
        } : new ReturnSaleRespons();
    }
}