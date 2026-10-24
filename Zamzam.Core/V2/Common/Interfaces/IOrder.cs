using Zamzam.Domain.V2.Entites;
using Zamzam.Domain.V2.Types;

namespace Zamzam.Domain.V2.Common.Interfaces;

public interface IOrder : IEntity
{
    DateTime OrderDate { get; set; }
    decimal TotalPrice { get; set; }
    decimal TotalDiscount { get; set; }
    decimal TaxAmount { get; set; }
    decimal TaxPercent { get; set; }
    decimal NetPrice { get; set; }
    decimal TotalPayed { get; set; }
    decimal TotalRemaining { get; set; }
    OrderType OrderType { get; set; }
    InvoiceType InvoiceType { get; set; }
    OrderStatus Status { get; set; }
    PaymentStatus PaymentStatus { get; set; }
    Guid EmployeeId { get; set; }
    Employee? Employee { get; set; }
    string? ReferenceNumber { get; set; }
    string? Currency { get; set; }
    string? Notes { get; set; }
    ICollection<OrderDetail> OrderDetails { get; set; }

    // Read-only computed helpers from the entity
    decimal CalculatedNetPrice { get; }
    decimal Outstanding { get; }

    // Behavior implemented by the entity
    void RecalculateFromDetails();
}
