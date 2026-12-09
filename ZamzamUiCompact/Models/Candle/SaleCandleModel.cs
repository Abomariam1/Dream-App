using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Candle;

public class SaleCandleModel : Model
{
    public Guid MaintenanceId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid CandleId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime MaintenanceDate { get; set; }
    public Guid EmployeeId { get; set; }
    public string Notes { get; set; } = string.Empty;
}

