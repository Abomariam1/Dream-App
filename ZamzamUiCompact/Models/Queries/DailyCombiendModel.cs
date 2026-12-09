using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Queries;

public class DailyCombiendModel: Model
{
    public string CollectorName { get; set; } = string.Empty;
    public decimal Total { get; set; }

}

