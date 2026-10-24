using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;

public class CustomerInstallment : BaseAuditableEntity
{
    public int CustomerId { get; set; }
    public Guid CustomerGuid { get; set; }
    public Guid OrderID { get; set; }
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    public DateTime LastPayment { get; set; }
    public bool IsFinished { get; set; }
    public virtual Customer? Customer { get; set; }
    public virtual List<Installment>? Installments { get; set; }
    public virtual ICollection<ProductInstallment>? ProductInstallments { get; set; } = null;
}

