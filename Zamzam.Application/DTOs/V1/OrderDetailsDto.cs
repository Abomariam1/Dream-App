using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1;

public class OrderDetailsDto : DtoBase
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public decimal Payed { get; set; }
    public decimal Total { get; set; }

    public static implicit operator OrderDetailsDto(OrderDetail v) => v != null ? new()
    {
        OrderId = v.OrderId,
        ProductId = v.ProductId,
        ProductName = v.Product?.Name ?? "",
        Quantity = v.Quantity,
        Price = v.Price,
        Discount = v.Discount,
        Payed = v.Payed,
        Total = v.TotalPrice,
        CreatedBy = v.CreatedBy,
        CreatedDate = v.CreatedDate,
        UpdatedBy = v.UpdatedBy,
        UpdatedDate = v.UpdatedDate,
    }
    : new();
}


