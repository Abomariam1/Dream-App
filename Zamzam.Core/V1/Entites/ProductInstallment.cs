using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;

public class ProductInstallment : BaseAuditableEntity
{
    public int CustomerInstallmentId { get; set; }
    public decimal InstalmentValue { get; set; }
    public decimal Balance { get; set; }
    public DateTime PayedOn { get; set; }
    public Guid OrderId { get; set; } = Guid.Empty;
    public Guid ProductId { get; set; } = Guid.Empty;
    public virtual CustomerInstallment? CustomerInstallment { get; set; } = null;
    public virtual ICollection<Installment> Installments { get; set; } = [];
}
