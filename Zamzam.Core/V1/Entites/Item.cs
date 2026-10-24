using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;

public class Item : BaseAuditableEntity
{
    public string Name { get; set; } = "";
    public decimal PurchasingPrice { get; set; }
    public decimal SellingCashPrice { get; set; }
    public decimal InstallmentPrice { get; set; }
    public decimal InstallmentValue { get; set; }
    public int Balance { get; set; }
    public int ItemCategoryId { get; set; }
    public Guid ItemCategoryGuid { get; set; }
    public virtual ItemCategory? ItemCategory { get; set; }
    public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    public virtual ICollection<Maintenance>? Maintenances { get; set; }
    public virtual ICollection<FilterCandle>? FilterCandels { get; set; }

}
