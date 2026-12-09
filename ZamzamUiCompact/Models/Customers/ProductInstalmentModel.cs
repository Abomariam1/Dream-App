using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Customers;

public class ProductInstalmentModel : Model
{
    public Guid CustomerInstallmentId { get; set; }
    public decimal InstalmentValue { get; set; }
    public decimal Balance { get; set; }
    public DateTime PayedOn { get; set; }
    public Guid OrderId { get; set; } = Guid.Empty;
    public Guid ProductId { get; set; } = Guid.Empty;
    public string ProductName { get; set; } = string.Empty;

    public List<InstallmentModel> Installments { get; set; } = [];

}
