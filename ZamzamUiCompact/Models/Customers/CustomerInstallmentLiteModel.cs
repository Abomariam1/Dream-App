using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Customers;
public class CustomerInstallmentLiteModel : Model
{
    public string Villagename { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public decimal Balance { get; set; }

}
