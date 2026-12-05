using Dream.Application.DTOs.V1.Candles;
using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1.Maintenances;

public class MaintenanceItemDto
{
    public Guid MaintenanceId { get; set; }
    public Guid ProductId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<CandleLiteDto> Candles { get; set; } = [];

    public static explicit operator MaintenanceItemDto(Maintenance v) => v is null ? new MaintenanceItemDto()
        :
        new MaintenanceItemDto()
        {
            MaintenanceId = v.Id,
            ProductId = v.ProductId,
            ItemName = v.Product?.Name ?? string.Empty,
            CategoryId = v.Product?.ProductCategoryId ?? Guid.Empty,
            CategoryName = v.Product?.ProductCategory != null ? v.Product.ProductCategory.CategoryName : "",
            Candles = v.Product?.FilterCandels != null ? (List<CandleLiteDto>)v.Product.FilterCandels
            .Select(x => (x.Candle != null ? (CandleLiteDto)x.Candle : new CandleLiteDto()))
            : []

        };
}

