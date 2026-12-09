using ZamzamUiCompact.Models.Candle;
using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Maintenances;

public class MaintenanceItemModel : Model
{
    public Guid MaintenanceId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public Guid CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public List<CandleLiteModel> Candles { get; set; } = [];
}

