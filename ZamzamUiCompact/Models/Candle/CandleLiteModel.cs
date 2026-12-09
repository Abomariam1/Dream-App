using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Candle;

public class CandleLiteModel : Model
{
    public Guid CandleId { get; set; }
    public string CandleName { get; set; } = string.Empty;

}

