using Dream.Domain.V1.Common;

namespace Dream.Domain.V1.Entites;

public class CustomerInstallment : BaseAuditableEntity
{
    public Guid CustomerId { get; set; }
    public Guid OrderID { get; set; }
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    public DateTime LastPayment { get; set; }
    public bool IsFinished { get; set; }
    public virtual Customer? Customer { get; set; }
    public virtual ICollection<ProductInstallment>? ProductInstallments { get; set; } = null;
}

