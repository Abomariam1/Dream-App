using ZamzamUiCompact.Models.Common;

namespace ZamzamUiCompact.Models.Queries;

public class SalesCollectorQueryModel : Model
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public Guid VillageId { get; set; }
    public string VillageName { get; set; } = string.Empty;
    public int SalesId { get; set; }
    public DateTime SalesDate { get; set; }
    public decimal Total { get; set; }
    public decimal Payed { get; set; }
    public decimal Remainnig { get; set; }
    public Guid EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;

}

