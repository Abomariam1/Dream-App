using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.ReportsModel;

public class InstallmentReceiptModel : Model
{
    public string CustomerId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Items { get; set; } = string.Empty;
    public string Remain { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Payed { get; set; } = string.Empty;
    public string Count { get; set; } = string.Empty;

}
