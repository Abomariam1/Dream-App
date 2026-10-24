using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Common.Interfaces;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Domain.V1.Entites;


public class Order: BaseAuditableEntity, IOrder
{
    public DateTime OrderDate { get; set; } //تاريخ العملية
    public decimal TotalPrice { get; set; } // اجمالي السعر
    public decimal TotalDiscount { get; set; } // اجمالي الخصم
    public decimal NetPrice { get; set; } // صافي السعر
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public OrderType OrderType { get; set; } // نوع العملية {بيع, شراء, مرتجع مبيعات, مرتجع مشتريات } و
    public InvoiceType InvoiceType { get; set; } // نوع الفاتورة {كاش,اجل} و
    public int EmployeeId { get; set; } // الموظف المسؤول عن العملية
    public Guid EmployeeGuid { get; set; } // الموظف المسؤول عن العملية
    public virtual Employee? Employee { get; set; }
    public virtual required ICollection<OrderDetail> OrderDetails { get; set; }
}
