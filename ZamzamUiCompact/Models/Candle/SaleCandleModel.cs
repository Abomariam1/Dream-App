namespace ZamzamUiCompact.Models.Candle;

public class SaleCandleModel: Model
{
    public int MaintenanceId { get; set; }
    public int CustomerId { get; set; }
    public int CandleId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime MaintenanceDate { get; set; }
    public int EmployeeId { get; set; }
    public string Notes { get; set; } = string.Empty;
}

