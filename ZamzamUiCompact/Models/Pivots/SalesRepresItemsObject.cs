using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Pivots;

public class SalesRepresItemsObject : Model
{
    public string ProductName { get; set; } = string.Empty;
    public string RepresintativeItem { get; set; } = string.Empty;
    public int GrandQuantity { get; set; }
}

