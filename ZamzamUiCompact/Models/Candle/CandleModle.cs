using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Candle;

public class CandleModle : Model
{
    public Guid CandleId { get; set; }
    public string CandleName { get; set; } = string.Empty;
    public byte CandelType { get; set; }
    public int LifeExpectancy { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }

}

