using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models;

public class PurchaseModel : Model
{
    public int SuppInvID { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal TotalPayed { get; set; }
    public decimal TotalRemaining { get; set; }
    public int InvoiceType { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid SupplierId { get; set; }
    public List<OrderDetailsModel>? Details { get; set; }
    public string? CreatedBy { get; set; }

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not PurchaseModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return SuppInvID == other.SuppInvID
            && OrderDate == other.OrderDate;

    }
    public override int GetHashCode()
    {
        return HashCode.Combine(SuppInvID, SupplierId, TotalPrice, TotalDiscount, TotalPayed, TotalRemaining, InvoiceType, EmployeeId);
    }

}
