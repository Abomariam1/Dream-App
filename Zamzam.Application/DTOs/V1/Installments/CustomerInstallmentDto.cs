using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1.Installments;
public class CustomerInstallmentDto
{
    public int CustomerInstallmentId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public bool IsFinished { get; set; }
    public List<InstallmentDto>? InstallmentsDto { get; set; }

    public static explicit operator CustomerInstallmentDto(CustomerInstallment? v) =>

        v is not null ? new()
        {
            CustomerInstallmentId = v.Id,
            CustomerId = v.CustomerId,
            CustomerName = v.Customer != null ? v.Customer.Name : "",
            Balance = v.Balance,
            InstalmentValue = v.InstalmentValue,
            IsFinished = v.IsFinished,
            VillageName = v.Customer!.Village != null ? v.Customer.Village.ArabicName : "",
            InstallmentsDto = v.Installments?.Select(inst => (InstallmentDto)inst).ToList()
        } :
        new();
}

