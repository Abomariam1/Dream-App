namespace Zamzam.Application.DTOs.V1.Pivots;
public class CollectorItemsPivot
{
    public int CollectorId { get; set; }
    public string CollectorName { get; set; } = string.Empty;
    public int ItemCount { get; set; }
    public decimal TotalValue { get; set; }
    public decimal TotalPayed { get; set; }
}
