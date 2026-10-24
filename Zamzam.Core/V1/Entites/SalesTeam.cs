using Zamzam.Domain.V1.Common;

namespace Zamzam.Domain.V1.Entites;
public class SalesTeam: BaseAuditableEntity
{
    public int OrderId { get; set; }
    public Guid OrderGuid { get; set; }
    public int EmployeeId { get; set; }
    public Guid EmployeeGuid { get; set; }
    public virtual SaleOrder? Order { get; set; }
    public virtual Employee? Employee { get; set; }
}

