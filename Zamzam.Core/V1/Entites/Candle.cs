using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Domain.V1.Entites;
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

