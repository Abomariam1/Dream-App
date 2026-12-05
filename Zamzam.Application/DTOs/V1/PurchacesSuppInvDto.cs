using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1;

public class PurchacesSuppInvDto
{
    public Guid PurchaseId { get; set; }
    public int SuppInvID { get; set; } // رقم فاتورة المورد

    public static implicit operator PurchacesSuppInvDto(PurchaseOrder v) => new()
    {
        PurchaseId = v.Id,
        SuppInvID = v.InvoiceNumber,
    };

}
