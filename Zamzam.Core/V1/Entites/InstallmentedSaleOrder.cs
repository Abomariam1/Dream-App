namespace Dream.Domain.V1.Entites;

public class InstallmentedSaleOrder : SaleOrder
{
    public decimal InstallmentValue { get; set; }
    public int InstallmentPeriodInMonths { get; set; }
    public DateTime EndOfInstallmentDate { get; set; }
    public virtual ICollection<ProductInstallment>? ProductInstallments { get; set; }
}
