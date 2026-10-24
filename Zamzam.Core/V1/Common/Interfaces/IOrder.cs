using Zamzam.Domain.V1.Entites;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Domain.V1.Common.Interfaces;

public interface IOrder: IEntity
{
    public DateTime OrderDate { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal TotalDiscount { get; set; }
    public decimal NetPrice { get; set; }
    public decimal TotalPayed { get; set; } // اجمالي المدفوع
    public decimal TotalRemaining { get; set; } // اجمالي المتبقي
    public OrderType OrderType { get; set; } // نوع العملية {بيع, شراء, مرتجع مبيعات, مرتجع مشتريات } و
    public InvoiceType InvoiceType { get; set; } // نوع الفاتورة {كاش,اجل} و
    public int EmployeeId { get; set; } // الموظف المسؤول عن العملية
    public ICollection<OrderDetail> OrderDetails { get; set; }

}
