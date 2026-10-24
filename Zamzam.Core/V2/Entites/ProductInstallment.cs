using Zamzam.Domain.V2.Common;

namespace Zamzam.Domain.V2.Entites;

public class ProductInstallment : BaseAuditableEntity
{
    /// <summary>
    /// Identifier linking this installment plan to a specific customer's installment plan.
    /// </summary>
    public Guid CustomerInstallmentId { get; set; }
    /// <summary>
    /// Identifier linking this installment plan to a specific order detail (product in the order).
    /// </summary>
    public Guid OrderDetailId { get; set; }

    /// <summary>
    /// Per-instalment amount (monetary value).
    /// </summary>
    public decimal MonthlyInstalment { get; set; } //(المبلغ لكل قسط (القيمة النقدية).

    /// <summary>
    /// Total monetary amount to be paid over the full plan.
    /// </summary>
    public decimal TotalAmount { get; set; } //إجمالي المبلغ النقدي الذي يجب دفعه طوال الخطة.

    /// <summary>
    /// Amount that has been paid so far.
    /// </summary>
    public decimal PaidAmount { get; set; } //المبلغ الذي تم دفعه حتى الآن.

    /// <summary>
    /// Number of months that are overdue (past due).
    /// </summary>
    public int MonthsOverdue { get; set; } //عدد الأشهر المتأخرة (المتأخرة عن السداد).

    /// <summary>
    /// Total number of instalments in the plan.
    /// </summary>
    public int TotalInstalments { get; set; } //إجمالي عدد الأقساط في الخطة.

    /// <summary>
    /// Number of instalments that have been paid.
    /// </summary>
    public int InstalmentsPaid { get; set; } //عدد الأقساط التي تم سدادها.

    /// <summary>
    /// Whether the installment plan is finished (all instalments paid or balance is zero/negative).
    /// </summary>
    public bool IsFinished { get; set; }

    public virtual CustomerInstallment? CustomerInstallment { get; set; }
    public virtual OrderDetail? OrderDetail { get; set; }
    public virtual ICollection<Installment>? Installments { get; set; }
}
