
using Dream.Domain.V1.Common;
using Dream.Domain.V1.Common.Interfaces;

namespace Dream.Domain.V1.Entites;

public class OrderDetail : BaseAuditableEntity, IOrderDetail
{
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public decimal Discount { get; set; }
    public decimal Payed { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal NetPrice { get; set; }
    public bool IsReturned { get; set; } = false;
    public virtual Order? Order { get; set; }
    public virtual Product? Product { get; set; }
    public virtual ICollection<Maintenance>? Maintenances { get; set; }
}
