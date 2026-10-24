using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Common.Interfaces;

namespace Zamzam.Domain.V2.Entites;

public class OrderDetail : BaseAuditableEntity, IOrderDetail
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public int ItemId { get; set; }
    public Guid ItemGuid { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalPrice { get; set; }
    public bool IsReturned { get; set; } = false;
    public virtual Order? Order { get; set; }
    public virtual Product? Product { get; set; }
    public virtual ICollection<Maintenance>? Maintenances { get; set; }
}
