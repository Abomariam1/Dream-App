
using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Common.Interfaces;

namespace Zamzam.Domain.V1.Entites;

public class OrderDetail : BaseAuditableEntity, IOrderDetail
{
    public int OrderId { get; set; }
    public Guid OrderGuid { get; set; }
    public int ItemId { get; set; }
    public Guid ItemGuid { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public decimal Payed { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal NetPrice { get; set; }
    public bool IsReturned { get; set; } = false;
    public virtual Order? Order { get; set; }
    public virtual Item? Item { get; set; }
    public virtual ICollection<Maintenance>? Maintenances { get; set; }
}
