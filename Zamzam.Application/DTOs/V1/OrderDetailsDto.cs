using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1;

public class OrderDetailsDto : DtoBase
{
    public int OrderId { get; set; }
    public Guid OrderGuid { get; set; }
    public int ItemId { get; set; }
    public Guid ItemGuid { get; set; }
    public string? ItemName { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public decimal Payed { get; set; }
    public decimal Total { get; set; }

    public static implicit operator OrderDetailsDto(OrderDetail v) => v != null ? new()
    {
        OrderId = v.OrderId,
        OrderGuid = v.OrderGuid,
        ItemId = v.ItemId,
        ItemGuid = v.ItemGuid,
        ItemName = v.Item?.Name ?? "",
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


