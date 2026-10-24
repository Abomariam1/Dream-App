namespace Zamzam.Application.DTOs.V1;
public class CollectorVillageResponse
{
    public int CollectorId { get; set; }
    public string CollectorName { get; set; } = string.Empty;
    public int VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public int CustomerCount { get; init; }
    public decimal TotalBalance { get; init; }

}

