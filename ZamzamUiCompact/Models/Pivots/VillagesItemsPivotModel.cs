namespace ZamzamUiCompact.Models.Pivots;
public class VillgaesItemsPivotModel: Model
{
    public string VillageName { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public string CollectorName { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
