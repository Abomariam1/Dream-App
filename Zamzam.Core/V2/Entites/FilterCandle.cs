using Dream.Domain.V2.Common;
using Dream.Domain.V2.Types;

namespace Dream.Domain.V2.Entites;
public class FilterCandle: BaseAuditableEntity
{
    public Guid FilterId { get; set; }
    public Guid CandleId { get; set; }
    public FilterType FilterType { get; set; }
    public Product? Filter { get; set; }
    public Candle? Candle { get; set; }

}

