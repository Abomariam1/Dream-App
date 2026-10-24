namespace ZamzamUiCompact.Models;

public class OrderDetailsModel : Model
{
    public int OrderId { get; set; }
    public int ItemId { get; set; }
    public string? ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public decimal Payed { get; set; }
    public decimal Total { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdateddBy { get; set; }

    public override bool Equals(object? obj)
    {
        if(obj == null) return false;
        if(ReferenceEquals(this, obj)) return true;
        if(obj is not OrderDetailsModel other) return false;
        if(ReferenceEquals(this, other)) return true;

        return OrderId == other.OrderId
            && ItemId == other.ItemId;

    }
    public override int GetHashCode()
    {
        return HashCode.Combine(OrderId, ItemId, ItemName, Quantity, Price, Discount, Payed, Total);
    }
}
