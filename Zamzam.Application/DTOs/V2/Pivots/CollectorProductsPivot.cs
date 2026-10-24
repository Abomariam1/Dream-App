namespace Zamzam.Application.DTOs.V2.Pivots;

public class CollectorProductsPivot
{
    public Guid CollectorId { get; set; }
    public string CollectorName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
    public decimal TotalValue { get; set; }
    public decimal TotalPayed { get; set; }
}
