using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Pivots;

public class CollectorsItemsPivot : Model
{
    public string CollectorName { get; set; } = string.Empty;
    public int ProductsCount { get; set; }
    public decimal TotalValue { get; set; }
    public decimal TotalPayed { get; set; }

}
