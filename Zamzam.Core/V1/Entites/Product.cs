using Dream.Domain.V1.Common;

namespace Dream.Domain.V1.Entites;

public class Product : BaseAuditableEntity
{
    public string Name { get; set; } = "";
    public decimal PurchasingPrice { get; set; }
    public decimal SellingCashPrice { get; set; }
    public decimal InstallmentPrice { get; set; }
    public decimal InstallmentValue { get; set; }
    public int Balance { get; set; }
    public Guid ProductCategoryId { get; set; }
    public virtual ProductCategory? ProductCategory { get; set; }
    public virtual ICollection<OrderDetail>? OrderDetails { get; set; }
    public virtual ICollection<Maintenance>? Maintenances { get; set; }
    public virtual ICollection<FilterCandle>? FilterCandels { get; set; }
    public virtual ICollection<ProductInstallment>? ProductInstallments { get; set; }
}
