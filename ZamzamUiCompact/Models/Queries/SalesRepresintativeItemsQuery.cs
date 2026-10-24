namespace ZamzamUiCompact.Models.Queries;
public class SalesRepresintativeItemsQuery: Model
{
    public int ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}

