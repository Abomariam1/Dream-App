using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Customers;

public class CollectorCustomerModel : Model
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerAddress { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public int ProductsCount { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal TotalPayed { get; set; }
    public DateTime LastPayment { get; set; }
    public string VillageName { get; set; } = string.Empty;

}

