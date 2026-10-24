using Zamzam.Application.DTOs.V1.Candles;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1.Maintenances;
public class MaintenanceItemDto
{
    public int MaintenanceId { get; set; }
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<CandleLiteDto> Candles { get; set; } = [];

    public static explicit operator MaintenanceItemDto(Maintenance v) => v is null ? new MaintenanceItemDto()
        :
        new MaintenanceItemDto()
        {
            MaintenanceId = v.Id,
            ItemId = v.ItemId,
            ItemName = v.Item?.Name ?? string.Empty,
            CategoryId = v.Item?.ItemCategoryId ?? 0,
            CategoryName = v.Item?.ItemCategory != null ? v.Item.ItemCategory.CategoryName : "",
            Candles = v.Item?.FilterCandels != null ? (List<CandleLiteDto>)v.Item.FilterCandels
            .Select(x => (x.Candle != null ? (CandleLiteDto)x.Candle : new CandleLiteDto()))
            : []

        };
}

