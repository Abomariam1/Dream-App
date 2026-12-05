using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;

namespace Dream.Application.DTOs.V1;

public class PurchaseDto : DtoBase
{
    public Guid PurchaseId { get; set; }
    public int SuppInvID { get; set; } // رقم فاتورة المورد
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public InvoiceType InvoiceType { get; set; } // كاش او اجل
    public Guid EmployeeId { get; set; }
    public Guid SupplierId { get; set; }
    public List<OrderDetailsDto> Details { get; set; } = [];


    public static implicit operator PurchaseDto(PurchaseOrder? v) => v is not null ? new()
    {
        PurchaseId = v.Id,
        SuppInvID = v.InvoiceNumber,
        OrderDate = v.OrderDate,
        TotalPrice = v.TotalPrice,
        TotalDiscount = v.TotalDiscount,
        TotalPayed = v.TotalPayed,
        TotalRemaining = v.TotalRemaining,
        InvoiceType = v.InvoiceType,
        EmployeeId = v.EmployeeId,
        SupplierId = v.SupplierId,
        Details = (List<OrderDetailsDto>)[.. v.OrderDetails] ?? [],
        CreatedBy = v.CreatedBy,
        CreatedDate = v.CreatedDate,
        UpdatedBy = v.UpdatedBy,
        UpdatedDate = v.UpdatedDate,
    }
    : new PurchaseDto();
}
