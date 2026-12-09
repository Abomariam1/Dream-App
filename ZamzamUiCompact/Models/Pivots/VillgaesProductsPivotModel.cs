using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Pivots;

public class VillgaesProductsPivotModel : Model
{
    public string VillageName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string CollectorName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
