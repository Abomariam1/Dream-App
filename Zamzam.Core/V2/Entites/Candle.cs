using Dream.Domain.V2.Common;
using Dream.Domain.V2.Entites;
using Dream.Domain.V2.Types;

namespace Dream.Domain.V2.Entites;
public class Candle: BaseAuditableEntity
{
    public string CandleName { get; set; } = string.Empty;
    public CandleType CandelType { get; set; }
    public int LifeExpectancy { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal SellingPrice { get; set; }
    public virtual ICollection<MaintenanceDetail>? MaintenanceDetails { get; set; }
    public virtual ICollection<FilterCandle>? FilterCandels { get; set; }

}

