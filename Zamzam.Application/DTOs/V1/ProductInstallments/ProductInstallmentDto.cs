using Dream.Application.DTOs.V1.Installments;
using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1.ProductInstallments;

public class ProductInstallmentDto
{
    public Guid Id { get; set; }
    public Guid CustomerInstallmentId { get; set; }
    public decimal InstalmentValue { get; set; }
    public decimal Balance { get; set; }
    public DateTime PayedOn { get; set; }
    public Guid OrderId { get; set; } = Guid.Empty;
    public Guid ProductId { get; set; } = Guid.Empty;
    public string ProductName { get; set; } = string.Empty;
    public ICollection<InstallmentDto>? Installments { get; set; } = new List<InstallmentDto>();
    public static explicit operator ProductInstallmentDto(ProductInstallment? v) =>
    v is not null ? new()
    {
        Id = v.Id,
        CustomerInstallmentId = v.CustomerInstallmentId,
        InstalmentValue = v.InstalmentValue,
        Balance = v.Balance,
        PayedOn = v.PayedOn,
        OrderId = v.OrderId,
        ProductId = v.ProductId,
        ProductName = v.Product.Name,
        Installments = v.Installments is null ? [] : v.Installments.Select(x => (InstallmentDto)x).ToList()
    } :
    new();

}
