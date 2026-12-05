using Dream.Domain.V1.Common;

namespace Dream.Domain.V1.Entites;

public class Installment : BaseAuditableEntity
{
    public Guid ProductInstallmentId { get; set; }
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public virtual Employee? Employee { get; set; }
    public virtual ProductInstallment? ProductInstallment { get; set; }
}
