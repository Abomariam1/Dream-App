using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Maintenances;

public class PrintCustomersToMaintenanceModel: Model
{
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Village { get; set; } = string.Empty;
    public string Candles { get; set; } = string.Empty;

}

