namespace Dream.Application.DTOs.V1.CustomerInstallments;

public class InstallmentsDetailsDto
{
    public Guid InstallmentId { get; set; }
    public Guid ProductInstalmentId { get; set; }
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

