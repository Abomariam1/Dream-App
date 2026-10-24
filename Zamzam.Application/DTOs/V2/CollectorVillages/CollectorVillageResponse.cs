namespace Zamzam.Application.DTOs.V2.CollectorVillages;

public class CollectorVillageResponse
{
    public Guid CollectorId { get; set; }
    public string CollectorName { get; set; } = string.Empty;
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public int CustomerCount { get; init; }
    public decimal TotalBalance { get; init; }

}

