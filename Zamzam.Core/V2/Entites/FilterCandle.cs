using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Types;

namespace Zamzam.Domain.V2.Entites;
public class FilterCandle: BaseAuditableEntity
{
    public Guid FilterId { get; set; }
    public Guid CandleId { get; set; }
    public FilterType FilterType { get; set; }
    public Product? Filter { get; set; }
    public Candle? Candle { get; set; }

}

