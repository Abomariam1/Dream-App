using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Candle;

public class MaintenanceModel : Model
{
    public Guid MaintenanceId { get; set; }
    public Guid OrderId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid ItemId { get; set; }
}

