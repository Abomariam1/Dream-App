using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;

public class Installment : BaseAuditableEntity
{
    public int CustomerInstallmentId { get; set; }
    public Guid CustomerInstallmentGuid { get; set; }
    public int? ProductInstallmentId { get; set; }
    public Guid? ProductInstallmentGuid { get; set; }
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public string Notes { get; set; } = string.Empty;
    public int EmployeeId { get; set; }
    public Guid EmployeeGuid { get; set; }
    public virtual CustomerInstallment? CustomerInstallment { get; set; }
    public virtual Employee? Employee { get; set; }
    public virtual ProductInstallment? ProductInstallment { get; set; }
}
