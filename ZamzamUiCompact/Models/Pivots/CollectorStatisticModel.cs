namespace ZamzamUiCompact.Models.Pivots;
public class CollectorStatisticModel: Model
{
    public int VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public int ItemsCount { get; set; }
    public decimal ToBeCollecting { get; set; }
    public decimal Collected { get; set; }
}
