using Zamzam.Domain.V2.Common;

namespace Zamzam.Domain.V2.Entites;
public class MaintenanceDetail: BaseAuditableEntity
{
    public Guid MaintenanceId { get; set; }
    public Guid CandleId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid CustomerId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime MaintenanceDate { get; set; } = DateTime.Now;
    public string? Notes { get; set; }
    public virtual Candle? Candle { get; set; }
    public virtual Maintenance? Maintenances { get; set; }
    public virtual Employee? Employee { get; set; }
    public virtual Customer? Customer { get; set; }
}

