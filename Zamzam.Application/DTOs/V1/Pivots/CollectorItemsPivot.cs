namespace Dream.Application.DTOs.V1.Pivots;

public class CollectorItemsPivot
{
    public Guid CollectorId { get; set; }
    public string CollectorName { get; set; } = string.Empty;
    public int ProductsCount { get; set; }
    public decimal TotalValue { get; set; }
    public decimal TotalPayed { get; set; }
}
