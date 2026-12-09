using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Queries;

public class InstallmentCollectorDelayModel : Model
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Balance { get; set; }  // from CustomerInstallments
    public decimal InstalmentValue { get; set; } // from CustomerInstallments
    public decimal Payed { get; set; } // from CustomerInstallments
    public Guid VillageId { get; set; } //CollectorVillage
    public string VillageName { get; set; } = string.Empty; // CollectorVillage
    public DateTime LastPayment { get; set; } // Installments
    public string? Collector { get; set; }

}
