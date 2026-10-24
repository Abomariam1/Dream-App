using Zamzam.Domain.V2.Common;

namespace Zamzam.Domain.V2.Entites;
/// <summary>
/// Represents a customer's installment/payment plan for an order.
/// </summary>
public class CustomerInstallment : BaseAuditableEntity
{
    /// <summary>
    /// Identifier of the customer who owns this installment plan.
    /// </summary>
    public Guid CustomerId { get; set; }

    /// <summary>
    /// Date when the installment plan starts.
    /// </summary>
    public DateTime StartDate { get; set; } //تاريخ بدء خطة الأقساط.

    /// <summary>
    /// Date of the last payment. Nullable when no payments have been made.
    /// </summary>
    public DateTime LastPayment { get; set; } //تاريخ آخر دفعة. يمكن أن يكون null إذا لم يتم إجراء أي دفعات.

    /// <summary>
    /// Remaining balance calculated as <c>TotalAmount - PaidAmount</c>.
    /// This value is computed to avoid duplicate mutable state.
    /// </summary>
    public decimal Balance { get; set; } //الرصيد المتبقي المحسوب كـ TotalAmount - PaidAmount. يتم حساب هذا القيمة لتجنب حالة mutable state المكررة.

    /// <summary>
    /// Whether the installment plan is finished (all instalments paid or balance is zero/negative).
    /// </summary>
    public bool IsFinished { get; set; } //=> InstalmentsPaid >= TotalInstalments || Balance <= 0m;

    /// <summary>
    /// Navigation to the owning customer entity.
    /// </summary>
    public virtual Customer? Customer { get; set; }

    /// <summary>
    /// Related order details associated with this installment (if applicable).
    /// </summary>
    public virtual ICollection<ProductInstallment>? ProductInstallments { get; set; }
    public virtual ICollection<CustomerInstallmentDetails>? CustomerInstallmentDetails { get; set; }

}

