namespace Zamzam.Seeding.Models.Orders;

public class InstallmentSaleOrderModel : SaleOrderModel
{
    public int Id { get; set; }
    public decimal InstallmentValue { get; set; }
    public int InstallmentPeriodInMonths { get; set; }
    public DateTime EndOfInstallmentDate { get; set; }
}
