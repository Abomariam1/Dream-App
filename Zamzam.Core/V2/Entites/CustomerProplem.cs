using Dream.Domain.V2.Common;
using Dream.Domain.V2.Types;

namespace Dream.Domain.V2.Entites;
public class CustomerProplem: BaseAuditableEntity
{
    public Guid CustomerId { get; set; }
    public string Description { get; set; } = string.Empty;
    public ProplemType ProplemType { get; set; }
    public bool IsSolved { get; set; }
    public virtual Customer? Customer { get; set; }

}

