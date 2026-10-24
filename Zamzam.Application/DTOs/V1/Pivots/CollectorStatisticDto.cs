namespace Zamzam.Application.DTOs.V1.Pivots;
public class CollectorStatisticDto
{
    public int VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public int ItemsCount { get; set; }
    public decimal ToBeCollecting { get; set; }
    public decimal Collected { get; set; }

}
