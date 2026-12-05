namespace Dream.Application.DTOs.V1.Installments;

public class InstallmentCollectorDelayQuery
{
    public Guid CustomerInstallmentsId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    public decimal Payed { get; set; }
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public DateTime LastPayment { get; set; }
    public string? Collector { get; set; }
}

