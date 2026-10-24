namespace Zamzam.Application.DTOs.V2.CustomerInstallments;

public class CustomerInstallmentsDetailsDto
{
    public Guid InstallmentId { get; set; }
    public Guid CustomerInstallmentId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public decimal Balance { get; set; }
    public decimal InstallmentValue { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;

}

