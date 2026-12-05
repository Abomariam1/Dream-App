using Dream.Domain.V1.Common;

namespace Dream.Domain.V1.Entites;

public class ProductInstallment : BaseAuditableEntity
{
    public Guid CustomerInstallmentId { get; set; }
    public decimal InstalmentValue { get; set; }
    public decimal Balance { get; set; }
    public DateTime PayedOn { get; set; }
    public Guid OrderId { get; set; } = Guid.Empty;
    public Guid ProductId { get; set; } = Guid.Empty;
    public virtual CustomerInstallment? CustomerInstallment { get; set; } = null;
    public virtual Product? Product { get; set; }
    public virtual InstallmentedSaleOrder? InstallmentedSaleOrder { get; set; } = null;
    public virtual ICollection<Installment> Installments { get; set; } = [];

}
