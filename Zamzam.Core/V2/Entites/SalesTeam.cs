using Zamzam.Domain.V2.Common;

namespace Zamzam.Domain.V2.Entites;

public class SalesTeam : BaseAuditableEntity
{
    public Guid OrderId { get; set; }
    public Guid EmployeeId { get; set; }
    public virtual SaleOrder? SaleOrder { get; set; }
    public virtual Employee? Employee { get; set; }
}

