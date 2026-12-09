
using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.FilterCandle;

public class FilerCandleModel : Model
{
    public Guid FilterId { get; set; }
    public Guid CandleId { get; set; }
    public FilterType FilterType { get; set; }
}

