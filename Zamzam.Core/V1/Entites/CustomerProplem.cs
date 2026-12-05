using Dream.Domain.V1.Common;
using Dream.Domain.V1.Types;

namespace Dream.Domain.V1.Entites;

public class CustomerProplem : BaseAuditableEntity
{
    public Guid CustomerId { get; set; }
    public string Description { get; set; } = string.Empty;
    public ProplemType ProplemType { get; set; }
    public bool IsSolved { get; set; }
    public virtual Customer? Customer { get; set; }

}

