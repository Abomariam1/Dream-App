using System.ComponentModel.DataAnnotations.Schema;
using Zamzam.Domain.V2.Common;
using Zamzam.Domain.V2.Common.Interfaces;
using Zamzam.Domain.V2.Types;

namespace Zamzam.Domain.V2.Entites;

/// <summary>
/// Represents a business order, including financial totals, status, parties involved, and line item details.
/// </summary>
/// <remarks>The Order class encapsulates all key information for a single transaction, such as sales or
/// purchases. It tracks totals, discounts, taxes, payment status, and references to related entities like customers and
/// employees. Use the OrderDetails collection to manage individual line items. Computed properties such as
/// CalculatedNetPrice and Outstanding provide derived financial values and are not persisted by default. For
/// persistence of computed values, configure the corresponding properties as computed columns using the Entity
/// Framework Fluent API.</remarks>
public class Order : BaseAuditableEntity, IOrder
{
    /// <summary>
    /// Date and time when the order was created or executed.
    /// </summary>
    public DateTime OrderDate { get; set; }

    // Totals
    /// <summary>
    /// Sum of line totals before discounts and taxes.
    /// </summary>
    public decimal TotalPrice { get; set; }

    /// <summary>
    /// Total discount applied to the order.
    /// </summary>
    public decimal TotalDiscount { get; set; }

    /// <summary>
    /// Total tax amount applied to the order.
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// Tax percentage applied to the order (e.g. 14 for 14%).
    /// </summary>
    public decimal TaxPercent { get; set; }

    /// <summary>
    /// Net price after discounts and taxes according to business rules.
    /// </summary>
    public decimal NetPrice { get; set; }

    /// <summary>
    /// Total amount paid against this order.
    /// </summary>
    public decimal TotalPayed { get; set; }

    /// <summary>
    /// Remaining amount to be paid. This property is not mapped by EF by default
    /// and is derived from other totals. Setting this property will adjust
    /// <see cref="TotalPayed"/> so that the remaining amount matches the value.
    /// Configure as a computed column via Fluent API if you want it persisted.
    /// </summary>
    [NotMapped]
    public decimal TotalRemaining
    {
        get => Outstanding;
        set => TotalPayed = CalculatedNetPrice - value;
    }

    // Types / status
    /// <summary>
    /// The type of operation for this order (sale, purchase, return, ...).
    /// </summary>
    public OrderType OrderType { get; set; }

    /// <summary>
    /// The invoice type (cash or credit).
    /// </summary>
    public InvoiceType InvoiceType { get; set; }

    /// <summary>
    /// Business status of the order.
    /// </summary>
    public OrderStatus Status { get; set; } = OrderStatus.Draft;

    /// <summary>
    /// Payment status of the order.
    /// </summary>
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

    /// <summary>
    /// Employee responsible for the order.
    /// </summary>
    public Guid EmployeeId { get; set; }

    /// <summary>
    /// Navigation to the employee who created or handled the order.
    /// </summary>
    public virtual Employee? Employee { get; set; }

    // References / meta
    /// <summary>
    /// External reference number or invoice number.
    /// </summary>
    public string? ReferenceNumber { get; set; }

    /// <summary>
    /// Currency code for this order (ISO 4217), default is EGP.
    /// </summary>
    public string? Currency { get; set; } = "EGP";

    /// <summary>
    /// Optional notes or comments for the order.
    /// </summary>
    public string? Notes { get; set; }

    // Details
    /// <summary>
    /// Collection of order line details.
    /// </summary>
    public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    // Computed helpers (read-only)
    /// <summary>
    /// Calculated net price using totals and tax.
    /// Not persisted; configure as a computed column via Fluent API if needed.
    /// </summary>
    [NotMapped]
    public decimal CalculatedNetPrice => TotalPrice - TotalDiscount + TaxAmount;

    /// <summary>
    /// Outstanding amount still due for the order.
    /// Not persisted; use Fluent API to map a computed column if required.
    /// </summary>
    [NotMapped]
    public decimal Outstanding => CalculatedNetPrice - TotalPayed;

    /// <summary>
    /// Recalculates order totals from the current <see cref="OrderDetails"/> collection.
    /// This implementation uses runtime reflection to attempt to read common detail properties.
    /// Replace or extend with concrete logic if OrderDetail exposes known strongly-typed members.
    /// </summary>
    public void RecalculateFromDetails()
    {
        // Use strongly-typed properties from OrderDetail for calculations.
        if(OrderDetails == null || OrderDetails.Count == 0)
        {
            TotalPrice = 0m;
            TotalDiscount = 0m;
            NetPrice = CalculatedNetPrice;
            PaymentStatus = TotalPayed >= NetPrice ? PaymentStatus.Paid : (TotalPayed > 0 ? PaymentStatus.Partial : PaymentStatus.Unpaid);
            return;
        }

        // TotalPrice is defined as the sum of line totals before discounts (Price * Quantity)
        TotalPrice = OrderDetails.Sum(d => d.Price * d.Quantity);

        // TotalDiscount is the sum of per-line discounts
        TotalDiscount = OrderDetails.Sum(d => d.Discount);

        // Recalculate net price including tax
        NetPrice = TotalPrice - TotalDiscount + TaxAmount;

        PaymentStatus = TotalPayed >= NetPrice ? PaymentStatus.Paid : (TotalPayed > 0 ? PaymentStatus.Partial : PaymentStatus.Unpaid);
    }
}
