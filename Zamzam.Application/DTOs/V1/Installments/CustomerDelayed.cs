using Dream.Application.Features.V1.InstallmentPayment.Queries;

namespace Dream.Application.DTOs.V1.Installments;

public class CustomerDelayed
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Balance { get; set; }  // from CustomerInstallments
    public decimal TotalPayed { get; set; }  // from CustomerInstallments
    public string? Collector { get; set; }
    public string? Notes { get; set; }
    public DateTime LastPayment { get; set; } // Installments
    public decimal InstalmentValue { get; set; } // from CustomerInstallments
    public Guid VillageId { get; set; } //CollectorVillage
    public string VillageName { get; set; } = string.Empty; // CollectorVillage
    public List<DelayedItemsDetalis> ItemsDetalis { get; set; } = [];
}
