using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Queries;

public class PrintVillagesModel : Model
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public decimal Remain { get; set; }
    public decimal InstallmentValue { get; set; }
    public DateTime LastPayed { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Payed { get; set; }
    public int Count { get; set; }

}
