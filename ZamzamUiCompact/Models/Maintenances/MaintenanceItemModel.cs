using ZamzamUiCompact.Models.Candle;

namespace ZamzamUiCompact.Models.Maintenances;

public class MaintenanceItemModel: Model
{
    public int MaintenanceId { get; set; }
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<CandleLiteModel> Candles { get; set; } = [];
}

