using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.DTOs.V1.CustomerInstallments;
public class CustomerInstallmentsDetailsDto
{
    public int InstallmentId { get; set; }
    public int CustomerInstallmentId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public decimal Balance { get; set; }
    public decimal InstallmentValue { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public int VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;

    public static explicit operator CustomerInstallmentsDetailsDto(Installment v) =>
        v is null ? new() : new()
        {
            InstallmentId = v.Id,
            CustomerInstallmentId = v.CustomerInstallmentId,
            CustomerName = v.CustomerInstallment?.Customer?.Name ?? "",
            CustomerPhone = $"{v.CustomerInstallment?.Customer?.Phone1 ?? ""} {v.CustomerInstallment?.Customer?.Phone1 ?? ""}",
            PayedOn = v.PayedOn,
            Value = v.Value,
            Balance = v.CustomerInstallment?.Balance ?? 0,
            Notes = v.Notes,
            EmployeeName = v.Employee?.Name ?? ""
        };
}

