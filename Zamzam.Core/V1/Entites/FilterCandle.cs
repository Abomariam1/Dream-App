using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Domain.V1.Entites;
public class FilterCandle: BaseAuditableEntity
{
    public int FilterId { get; set; }
    public Guid FilterGuid { get; set; }
    public int CandleId { get; set; }
    public Guid CandleGuid { get; set; }
    public FilterType FilterType { get; set; }
    public Item? Filter { get; set; }
    public Candle? Candle { get; set; }

}

