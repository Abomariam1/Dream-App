namespace Dream.Application.DTOs.V1.Sales;

public class ProductInstallmentDto
{
    public Guid CustomerInstallmentId { get; set; }
    public Guid ProductId { get; set; }
    public Guid OrderId { get; set; }
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    public DateTime PayedOn { get; set; }
}
