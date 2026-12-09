using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Queries;

public class SalesInstalmentModel : Model
{
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int ProductsCount { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string VillageName { get; set; } = string.Empty;
    public DateTime SalesDate { get; set; }
    public DateTime LastPayment { get; set; }
    public decimal Total { get; set; }
    public decimal Payed { get; set; }
    public decimal Remainnig { get; set; }
    public string DelegateName { get; set; } = string.Empty;
    public string CollectorName { get; set; } = string.Empty;
}
