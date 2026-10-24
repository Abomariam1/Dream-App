namespace ZamzamUiCompact.Models.Customers;
public class CollectorCustomerModel: Model
{
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerAddress { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public int ItemsCount { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public decimal TotalPayed { get; set; }
    public DateTime LastPayment { get; set; }
    public string VillageName { get; set; } = string.Empty;

}

