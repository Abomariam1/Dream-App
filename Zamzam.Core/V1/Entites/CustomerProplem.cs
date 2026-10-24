using Zamzam.Domain.V1.Common;
using Zamzam.Domain.V1.Types;

namespace Zamzam.Domain.V1.Entites;
public class CustomerProplem: BaseAuditableEntity
{
    public int CustomerId { get; set; }
    public Guid CustomerGuid { get; set; }
    public string Description { get; set; } = string.Empty;
    public ProplemType ProplemType { get; set; }
    public bool IsSolved { get; set; }
    public virtual Customer? Customer { get; set; }

}

