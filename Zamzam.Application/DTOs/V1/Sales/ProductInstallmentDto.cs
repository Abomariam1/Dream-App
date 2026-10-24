namespace Zamzam.Application.DTOs.V1.Sales;

public class ProductInstallmentDto
{
    public int CustomerInstallmentId { get; set; }
    public Guid ProductId { get; set; }
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    public DateTime PayedOn { get; set; }
    public Guid OrderId { get; set; }
}
