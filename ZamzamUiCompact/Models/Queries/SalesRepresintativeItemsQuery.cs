using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Queries;

public class SalesRepresintativeItemsQuery : Model
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int ProductCount { get; set; }
}

