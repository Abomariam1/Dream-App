using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Pivots;

public class CollectorStatisticModel : Model
{
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public int ProductsCount { get; set; }
    public decimal ToBeCollecting { get; set; }
    public decimal Collected { get; set; }
}
