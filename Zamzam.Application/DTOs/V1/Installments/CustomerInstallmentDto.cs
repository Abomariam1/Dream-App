using Dream.Application.DTOs.V1.ProductInstallments;
using Dream.Domain.V1.Entites;

namespace Dream.Application.DTOs.V1.Installments;

public class CustomerInstallmentDto
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public bool IsFinished { get; set; }
    public List<ProductInstallmentDto>? ProductInstallments { get; set; }

    public static explicit operator CustomerInstallmentDto(CustomerInstallment? v) =>

        v is not null ? new()
        {
            Id = v.Id,
            CustomerId = v.CustomerId,
            CustomerName = v.Customer != null ? v.Customer.Name : "",
            Balance = v.Balance,
            InstalmentValue = v.InstalmentValue,
            IsFinished = v.IsFinished,
            VillageName = v.Customer!.Village != null ? v.Customer.Village.ArabicName : "",
            ProductInstallments = v.ProductInstallments is null ? [] : v.ProductInstallments.Select(x => (ProductInstallmentDto)x).ToList()
        } :
        new();
}

