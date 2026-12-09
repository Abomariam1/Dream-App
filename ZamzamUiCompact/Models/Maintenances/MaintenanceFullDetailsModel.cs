using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Maintenances;

public class MaintenanceFullDetailsModel : Model
{
    public Guid MaintenanceId { get; set; }
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public Guid ItemId { get; set; }
    public string ProdctName { get; set; } = string.Empty;
    public Guid CandleId { get; set; }
    public string CandleName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime MaintenanceDate { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;

}

