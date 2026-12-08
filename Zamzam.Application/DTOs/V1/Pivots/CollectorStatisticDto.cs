namespace Dream.Application.DTOs.V1.Pivots;

public class CollectorStatisticDto
{
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public int ProductsCount { get; set; }
    public decimal ToBeCollecting { get; set; }
    public decimal Collected { get; set; }

}
