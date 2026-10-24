using Zamzam.Domain.V2.Common;

namespace Zamzam.Domain.V2.Entites;

public class Customer : BaseAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Phone1 { get; set; } = string.Empty;
    public string? Phone2 { get; set; } = string.Empty;
    public string? Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; } = string.Empty;
    public long NationalCardId { get; set; }
    public string? Notes { get; set; } = string.Empty;
    public bool IsProplem { get; set; } = false;
    public bool IsBlackList { get; set; } = false;
    public Guid VillageId { get; set; }
    public virtual Village? Village { get; set; }
    public virtual ICollection<SaleOrder>? SaleOrders { get; set; }
    public virtual ICollection<ReturnSaleOrder>? ReturnSales { get; set; }
    public virtual ICollection<Maintenance>? Maintenances { get; set; }
    public virtual ICollection<CustomerProplem>? Proplems { get; set; }
    public virtual ICollection<MaintenanceDetail>? MaintenanceDetails { get; set; }

}
