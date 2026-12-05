using Dream.Domain.V1.Common;

namespace Dream.Domain.V1.Entites;

public class SalesTeam : BaseAuditableEntity
{
    public Guid OrderId { get; set; }
    public Guid EmployeeId { get; set; }
    public virtual SaleOrder? Order { get; set; }
    public virtual Employee? Employee { get; set; }
}

