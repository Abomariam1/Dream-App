using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;
public class MaintenanceDetail: BaseAuditableEntity
{
    public int MaintenanceId { get; set; }
    public Guid MaintenanceGuid { get; set; }
    public int CandleId { get; set; }
    public Guid CandleGuid { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime MaintenanceDate { get; set; } = DateTime.Now;
    public int EmployeeId { get; set; }
    public Guid EmployeeGuid { get; set; }
    public int CustomerId { get; set; }
    public Guid CustomerGuid { get; set; }
    public string? Notes { get; set; }
    public virtual Candle? Candle { get; set; }
    public virtual Maintenance? Maintenances { get; set; }
    public virtual Employee? Employee { get; set; }
}

