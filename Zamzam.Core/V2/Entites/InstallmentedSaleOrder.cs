namespace Zamzam.Domain.V2.Entites;

public class InstallmentedSaleOrder : SaleOrder
{
    public decimal InstallmentValue { get; set; }
    public int InstallmentPeriodInMonths { get; set; }
    public DateTime EndOfInstallmentDate { get; set; }
}
