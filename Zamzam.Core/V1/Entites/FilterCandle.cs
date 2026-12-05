using Dream.Domain.V1.Common;
using Dream.Domain.V1.Types;

namespace Dream.Domain.V1.Entites;

public class FilterCandle : BaseAuditableEntity
{
    public Guid FilterId { get; set; }
    public Guid CandleId { get; set; }
    public FilterType FilterType { get; set; }
    public Product? Filter { get; set; }
    public Candle? Candle { get; set; }

}

