namespace Zamzam.Application.DTOs.V1.Installments;
public class InstallmentCollectorDelayQuery
{
    public int CustomerInstallmentsId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal InstalmentValue { get; set; }
    public decimal Payed { get; set; }
    public int VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public DateTime LastPayment { get; set; }
    public string? Collector { get; set; }
}

