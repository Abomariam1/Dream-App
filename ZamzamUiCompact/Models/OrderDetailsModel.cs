using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models;

public class OrderDetailsModel : Model
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public decimal Payed { get; set; }
    public decimal Total { get; set; }
    public Guid CreatedBy { get; set; } = Guid.Empty;
    public Guid UpdatedBy { get; set; } = Guid.Empty;

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not OrderDetailsModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return OrderId == other.OrderId
            && ProductId == other.ProductId;

    }
    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, ProductId, ProductName, Quantity, Price, Discount, Payed, Total);
    }
}
